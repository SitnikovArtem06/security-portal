using SecurityPortal.Application;
using SecurityPortal.Domain;

namespace SecurityPortal.Application.Ports;

public interface IAssessmentRepository
{
    Task<AssessmentSnapshot> LoadAssessmentAsync(Guid objectId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, int>> GetCurrentScoresAsync(IReadOnlyList<Guid> objectIds, CancellationToken ct);
    Task SaveSubmissionAsync(QuestionnaireSubmission submission, IReadOnlyList<Answer> answers,
        IReadOnlyDictionary<string, decimal> baseValues, SecurityScore score, CancellationToken ct);
}
