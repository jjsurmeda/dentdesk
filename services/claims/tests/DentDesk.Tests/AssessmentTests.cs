using DentDesk.Api.Assessment;
using DentDesk.Api.Contracts;
using Xunit;

namespace DentDesk.Tests;

public sealed class AssessmentTests
{
    [Fact]
    public void SettlementSubtractsExcessAndDepreciationBeforeLiabilityShare()
    {
        var claim = BaseClaim() with { RepairEstimate = 1200, Depreciation = 100, LiabilityShare = 0.5m };
        var settlement = SettlementCalculator.Calculate(claim);
        Assert.Equal(400, settlement.Payable);
        Assert.Equal(4, settlement.Sources.Count);
        Assert.All(settlement.Sources, source => Assert.False(string.IsNullOrWhiteSpace(source.Source.Document)));
    }

    [Fact]
    public void SettlementPreservesExplicitLiabilityAndDepreciationSources()
    {
        var claim = BaseClaim() with
        {
            LiabilityEvidence = new("police-report", "2"),
            DepreciationEvidence = new("valuation", "3")
        };
        var settlement = SettlementCalculator.Calculate(claim);
        Assert.Equal(new EvidenceReference("police-report", "2"), settlement.Sources.Single(source => source.Code == "liability_share").Source);
        Assert.Equal(new EvidenceReference("valuation", "3"), settlement.Sources.Single(source => source.Code == "depreciation").Source);
    }

    [Fact]
    public void SettlementNeverReturnsANegativeAmount()
    {
        var settlement = SettlementCalculator.Calculate(BaseClaim() with { RepairEstimate = 100 });
        Assert.Equal(0, settlement.Payable);
    }

    [Fact]
    public void SettlementRejectsAnInvalidLiabilityShare()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SettlementCalculator.Calculate(BaseClaim() with { LiabilityShare = 1.1m }));
    }

    [Fact]
    public async Task InvalidNestedClaimDataIsRejectedBeforeAssessorsRun()
    {
        var service = Service();
        var missingPolicy = await Assert.ThrowsAsync<ArgumentException>(() => service.AssessAsync(BaseClaim() with { Policy = null! }));
        Assert.Contains("Policy is required", missingPolicy.Message);
        var missingDrivers = await Assert.ThrowsAsync<ArgumentException>(() => service.AssessAsync(BaseClaim() with
        {
            Policy = new("POL-001", true, null!, 300)
        }));
        Assert.Contains("Named drivers", missingDrivers.Message);
        var missingQuoteDocument = await Assert.ThrowsAsync<ArgumentException>(() => service.AssessAsync(BaseClaim() with
        {
            WorkshopQuote = new("", null, 200)
        }));
        Assert.Contains("Workshop quote document", missingQuoteDocument.Message);
    }

    [Fact]
    public async Task AssessorsRunConcurrentlyAndOutputIsStable()
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var assessors = Enum.GetValues<Assessor>().Reverse().Select(kind => new BlockingAssessor(kind, gate)).ToArray();
        var service = new AssessmentService(assessors);
        var assessment = service.AssessAsync(BaseClaim());
        Assert.Equal(5, assessors.Count(assessor => assessor.Started));
        Assert.False(assessment.IsCompleted);
        gate.SetResult();
        var decision = await assessment;
        Assert.Equal(Enum.GetValues<Assessor>(), decision.Findings.Select(result => result.Assessor));
        Assert.Equal(ClaimStatus.ReadyForReview, decision.Status);
    }

    [Fact]
    public async Task InjuryRoutesToAHumanEvenWhenOtherFindingsAreClear()
    {
        var decision = await Service().AssessAsync(BaseClaim() with { InjuryMentioned = true });
        Assert.Equal(ClaimStatus.HumanReviewRequired, decision.Status);
        Assert.Contains("human injury specialist", decision.Recommendation.Summary);
        Assert.Contains(decision.Recommendation.OpenQuestions, question => question.Contains("human injury specialist"));
    }

    [Theory]
    [InlineData("driver_not_named")]
    [InlineData("possible_total_loss")]
    [InlineData("quote_variance")]
    [InlineData("inconsistent_damage")]
    [InlineData("late_report")]
    [InlineData("third_party_details_missing")]
    public async Task WarningsRequireHumanReview(string expectedCode)
    {
        var claim = expectedCode switch
        {
            "driver_not_named" => BaseClaim() with { Driver = "Other Driver" },
            "possible_total_loss" => BaseClaim() with { VehicleValue = 500 },
            "quote_variance" => BaseClaim() with { WorkshopQuote = new("quote", "2", 2500) },
            "inconsistent_damage" => BaseClaim() with { DamageInconsistent = true },
            "late_report" => BaseClaim() with { ReportedAfterDeadline = true },
            "third_party_details_missing" => BaseClaim() with { ThirdPartyDetailsMissing = true },
            _ => throw new InvalidOperationException()
        };
        var decision = await Service().AssessAsync(claim);
        Assert.Equal(ClaimStatus.HumanReviewRequired, decision.Status);
        Assert.Contains(decision.Findings, result => result.Finding.Code == expectedCode && result.Finding.Severity == Severity.Warning);
    }

    [Fact]
    public async Task PendingAssessmentsDoNotClaimConfidence()
    {
        var decision = await Service().AssessAsync(BaseClaim());
        var damage = Assert.Single(decision.Findings, finding => finding.Assessor == Assessor.Damage);
        var liability = Assert.Single(decision.Findings, finding => finding.Assessor == Assessor.Liability);
        Assert.Equal(0, damage.Confidence);
        Assert.Equal(0, liability.Confidence);
        Assert.Contains("Review damage photos.", damage.OpenQuestions);
    }

    [Fact]
    public async Task ClearClaimStillRequiresAdjusterApproval()
    {
        var decision = await Service().AssessAsync(BaseClaim());
        Assert.Equal(ClaimStatus.ReadyForReview, decision.Status);
        Assert.Contains("adjuster", decision.Recommendation.Summary);
        Assert.DoesNotContain(decision.Audit, entry => entry.Contains("approved"));
    }

    private static ClaimFile BaseClaim() => new("DEMO-001", "Alex Tan", new("POL-001", true, ["Alex Tan"], 300), 8000, 1200,
        PoliceReport: "police-report");

    private static AssessmentService Service() => new(Enum.GetValues<Assessor>().Select(kind => new RuleAssessor(kind)));

    private sealed class BlockingAssessor(Assessor kind, TaskCompletionSource gate) : IAssessor
    {
        public Assessor Kind { get; } = kind;
        public bool Started { get; private set; }
        public async Task<AssessorResult> AssessAsync(ClaimFile claim, CancellationToken cancellationToken)
        {
            Started = true;
            await gate.Task.WaitAsync(cancellationToken);
            return new(Kind, new("test", "test"), [], 1, []);
        }
    }
}
