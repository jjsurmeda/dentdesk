using DentDesk.Api.Contracts;

namespace DentDesk.Api.Assessment;

public interface IAssessor
{
    Assessor Kind { get; }
    Task<AssessorResult> AssessAsync(ClaimFile claim, CancellationToken cancellationToken);
}
