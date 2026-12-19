using DentDesk.Api.Contracts;

namespace DentDesk.Api.Assessment;

public static class SettlementCalculator
{
    public static Settlement Calculate(ClaimFile claim)
    {
        if (claim.RepairEstimate < 0 || claim.Policy.Excess < 0 || claim.Depreciation < 0 ||
            claim.LiabilityShare < 0 || claim.LiabilityShare > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(claim), "Amounts must be nonnegative and liability share must be between zero and one.");
        }

        var payable = Math.Max(0, (claim.RepairEstimate - claim.Policy.Excess - claim.Depreciation) * claim.LiabilityShare);
        payable = decimal.Round(payable, 2, MidpointRounding.AwayFromZero);
        return new Settlement(claim.RepairEstimate, claim.Policy.Excess, claim.LiabilityShare, claim.Depreciation, payable,
        [
            new("repair_cost", claim.RepairEstimate, new("synthetic-repair-estimate")),
            new("excess", claim.Policy.Excess, new(claim.Policy.Number)),
            new("liability_share", claim.LiabilityShare, claim.LiabilityEvidence ?? new(claim.ClaimId)),
            new("depreciation", claim.Depreciation, claim.DepreciationEvidence ?? new(claim.ClaimId))
        ]);
    }
}
