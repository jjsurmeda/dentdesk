namespace DentDesk.Api.Contracts;

public enum Assessor { Coverage, Damage, RepairCost, Liability, FraudSignals }
public enum ClaimStatus { ReadyForReview, HumanReviewRequired }
public enum Severity { Info, Warning }

public sealed record EvidenceReference(string Document, string? Page = null, string? Photo = null, string? Quote = null);
public sealed record Finding(string Code, string Summary, Severity Severity = Severity.Info);
public sealed record AssessorResult(
    Assessor Assessor, Finding Finding, IReadOnlyList<EvidenceReference> Evidence,
    double Confidence, IReadOnlyList<string> OpenQuestions);

public sealed record Policy(string Number, bool Active, IReadOnlyList<string> NamedDrivers, decimal Excess);
public sealed record WorkshopQuote(string Document, string? Page, decimal Amount);
public sealed record ClaimFile(
    string ClaimId, string Driver, Policy Policy, decimal VehicleValue, decimal RepairEstimate,
    WorkshopQuote? WorkshopQuote = null, decimal LiabilityShare = 1m, decimal Depreciation = 0m,
    bool InjuryMentioned = false, bool DamageInconsistent = false, bool ReportedAfterDeadline = false,
    bool ThirdPartyDetailsMissing = false, string? PoliceReport = null,
    EvidenceReference? LiabilityEvidence = null, EvidenceReference? DepreciationEvidence = null);

public sealed record AmountEvidence(string Code, decimal Amount, EvidenceReference Source);
public sealed record Settlement(decimal RepairCost, decimal Excess, decimal LiabilityShare, decimal Depreciation, decimal Payable,
    IReadOnlyList<AmountEvidence> Sources);
public sealed record Recommendation(string Summary, IReadOnlyList<string> Reasons, IReadOnlyList<string> OpenQuestions);
public sealed record DecisionFile(
    string ClaimId, ClaimStatus Status, IReadOnlyList<AssessorResult> Findings, Settlement Settlement,
    Recommendation Recommendation, IReadOnlyList<string> Audit, string? ReviewReason = null);
