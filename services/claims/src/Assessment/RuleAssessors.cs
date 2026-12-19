using DentDesk.Api.Contracts;

namespace DentDesk.Api.Assessment;

public sealed class RuleAssessor(Assessor kind) : IAssessor
{
    public Assessor Kind { get; } = kind;

    public Task<AssessorResult> AssessAsync(ClaimFile claim, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var result = Kind switch
        {
            Assessor.Coverage => Coverage(claim),
            Assessor.Damage => Damage(claim),
            Assessor.RepairCost => RepairCost(claim),
            Assessor.Liability => Liability(claim),
            Assessor.FraudSignals => FraudSignals(claim),
            _ => throw new ArgumentOutOfRangeException(nameof(Kind))
        };
        return Task.FromResult(result);
    }

    private static AssessorResult Result(Assessor kind, string code, string summary, EvidenceReference evidence,
        Severity severity = Severity.Info, params string[] questions) =>
        Result(kind, code, summary, evidence, 1, severity, questions);

    private static AssessorResult Result(Assessor kind, string code, string summary, EvidenceReference evidence,
        double confidence, Severity severity = Severity.Info, params string[] questions) =>
        new(kind, new(code, summary, severity), [evidence], confidence, questions);

    private static AssessorResult Coverage(ClaimFile claim)
    {
        var evidence = new EvidenceReference(claim.Policy.Number);
        if (!claim.Policy.Active) return Result(Assessor.Coverage, "inactive_policy", "Policy is inactive.", evidence, Severity.Warning, "Confirm policy status.");
        if (!claim.Policy.NamedDrivers.Contains(claim.Driver, StringComparer.OrdinalIgnoreCase))
            return Result(Assessor.Coverage, "driver_not_named", "Driver is not named on the policy.", evidence, Severity.Warning, "Confirm whether the driver is covered.");
        if (claim.ReportedAfterDeadline)
            return Result(Assessor.Coverage, "late_report", "Claim was filed after the reporting deadline.", evidence, Severity.Warning, "Review reporting deadline and any exceptions.");
        return Result(Assessor.Coverage, "coverage_clear", "Policy is active and driver is named.", evidence);
    }

    private static AssessorResult Damage(ClaimFile claim)
    {
        var evidence = new EvidenceReference("synthetic-repair-estimate");
        return claim.RepairEstimate > claim.VehicleValue
            ? Result(Assessor.Damage, "possible_total_loss", "Repair estimate exceeds vehicle value.", evidence, Severity.Warning, "Review potential total loss.")
            : Result(Assessor.Damage, "damage_estimate_available", "Repair estimate is available; photo review is pending.", evidence, 0, Severity.Info, "Review damage photos.");
    }

    private static AssessorResult RepairCost(ClaimFile claim)
    {
        if (claim.WorkshopQuote is not { } quote) return Result(Assessor.RepairCost, "no_workshop_quote", "No workshop quote supplied.", new("synthetic-repair-estimate"));
        if (quote.Amount <= claim.RepairEstimate * 1.2m) return Result(Assessor.RepairCost, "quote_within_range", "Workshop quote is within 20% of the estimate.", new(quote.Document, quote.Page));
        return Result(Assessor.RepairCost, "quote_variance", "Workshop quote exceeds the system estimate by more than 20%.", new(quote.Document, quote.Page), Severity.Warning, "Review quote variance line by line.");
    }

    private static AssessorResult Liability(ClaimFile claim)
    {
        if (claim.ThirdPartyDetailsMissing) return Result(Assessor.Liability, "third_party_details_missing", "Third-party details are missing.", new("claim-file"), 0, Severity.Warning, "Obtain third-party details.");
        if (claim.PoliceReport is null) return Result(Assessor.Liability, "police_report_missing", "Police report is not supplied.", new("claim-file"), 0, Severity.Warning, "Obtain police report for liability review.");
        return Result(Assessor.Liability, "liability_pending_review", "Liability assessment needs human review.", new(claim.PoliceReport), 0, Severity.Info, "Confirm liability share from the evidence.");
    }

    private static AssessorResult FraudSignals(ClaimFile claim) => claim.DamageInconsistent
        ? Result(Assessor.FraudSignals, "inconsistent_damage", "Damage description is inconsistent with the reported accident; review signal only.", new("claim-file"), Severity.Warning, "Review inconsistency without inferring intent.")
        : Result(Assessor.FraudSignals, "no_rule_signal", "No inconsistency was detected by the scaffold rules.", new("claim-file"));
}
