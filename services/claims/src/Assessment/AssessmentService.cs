using DentDesk.Api.Contracts;

namespace DentDesk.Api.Assessment;

public sealed class AssessmentService(IEnumerable<IAssessor> assessors)
{
    private readonly IReadOnlyList<IAssessor> assessors = assessors.OrderBy(assessor => assessor.Kind).ToArray();

    public async Task<DecisionFile> AssessAsync(ClaimFile claim, CancellationToken cancellationToken = default)
    {
        if (claim is null) throw new ArgumentException("Claim file is required.", nameof(claim));
        if (string.IsNullOrWhiteSpace(claim.ClaimId)) throw new ArgumentException("Claim ID is required.", nameof(claim));
        if (string.IsNullOrWhiteSpace(claim.Driver)) throw new ArgumentException("Driver is required.", nameof(claim));
        if (claim.Policy is null) throw new ArgumentException("Policy is required.", nameof(claim));
        if (string.IsNullOrWhiteSpace(claim.Policy.Number)) throw new ArgumentException("Policy number is required.", nameof(claim));
        if (claim.Policy.NamedDrivers is null || claim.Policy.NamedDrivers.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Named drivers must be supplied and nonempty.", nameof(claim));
        if (claim.VehicleValue < 0) throw new ArgumentOutOfRangeException(nameof(claim), "Vehicle value cannot be negative.");
        if (claim.WorkshopQuote is { Amount: < 0 }) throw new ArgumentOutOfRangeException(nameof(claim), "Workshop quote cannot be negative.");
        if (claim.WorkshopQuote is not null && string.IsNullOrWhiteSpace(claim.WorkshopQuote.Document))
            throw new ArgumentException("Workshop quote document is required.", nameof(claim));
        if (assessors.Count != 5 || assessors.Select(assessor => assessor.Kind).Distinct().Count() != 5)
            throw new InvalidOperationException("Exactly five distinct assessors are required.");

        var findings = await Task.WhenAll(assessors.Select(assessor => assessor.AssessAsync(claim, cancellationToken)));
        var settlement = SettlementCalculator.Calculate(claim);
        var warnings = findings.Where(result => result.Finding.Severity == Severity.Warning).Select(result => result.Finding.Summary).ToArray();
        var questions = findings.SelectMany(result => result.OpenQuestions).Distinct().ToArray();
        if (claim.InjuryMentioned) questions = ["Route claim to a human injury specialist.", .. questions];
        var reviewRequired = claim.InjuryMentioned || warnings.Length > 0;
        var summary = claim.InjuryMentioned ? "Injury reported; route to a human injury specialist."
            : reviewRequired ? "Review flagged evidence before making a decision."
            : "Assessment complete; an adjuster must approve any decision.";
        return new(claim.ClaimId, reviewRequired ? ClaimStatus.HumanReviewRequired : ClaimStatus.ReadyForReview,
            findings, settlement, new(summary, warnings, questions),
            ["Five assessors completed concurrently.", "Settlement calculated in code.", "Recommendation prepared; no automatic decision."],
            claim.InjuryMentioned ? "Injury reported" : warnings.Length > 0 ? "Assessment flags" : null);
    }
}
