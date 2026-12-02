using SecurityPortal.Domain;
using SecurityPortal.Application.Ports;

namespace SecurityPortal.Application;

public record AssessmentSnapshot(
    QuestionnaireSubmission? Submission,
    IReadOnlyList<Answer> Answers,
    IReadOnlyList<ObjectBaseValue> BaseValues,
    SecurityScore? Score);

public class AssessmentService(PortalService portal, IAssessmentRepository repository, SecurityCatalog catalog)
{
    public QuestionnaireDefinition GetQuestionnaire(User user, string code)
    {
        if (user.Role is not (UserRole.Customer or UserRole.Operator))
            throw new PortalException(403, "forbidden");
        return catalog.GetQuestionnaire(code);
    }

    public IReadOnlyList<BaseValueDefinition> GetBaseValues(User user)
    {
        if (user.Role is not (UserRole.Customer or UserRole.Operator))
            throw new PortalException(403, "forbidden");
        return catalog.BaseValues;
    }

    public async Task<AssessmentSnapshot> GetAsync(User user, Guid objectId, CancellationToken ct)
    {
        await portal.GetObjectAsync(user, objectId, ct);
        return await repository.LoadAssessmentAsync(objectId, ct);
    }

    public async Task<AssessmentSnapshot> SubmitAsync(User user, Guid objectId, string questionnaireCode,
        IReadOnlyList<AnswerInput> answers, CancellationToken ct)
    {
        if (user.Role != UserRole.Customer) throw new PortalException(403, "forbidden");
        await portal.GetObjectAsync(user, objectId, ct);
        var questionnaire = catalog.GetQuestionnaire(questionnaireCode);
        var values = AssessmentCalculations.CalculateBaseValues(questionnaire, catalog.BaseValues, answers);
        var now = DateTimeOffset.UtcNow;
        var submission = new QuestionnaireSubmission
        {
            Id = Guid.NewGuid(), ProtectedObjectId = objectId, QuestionnaireCode = questionnaireCode,
            SubmittedByUserId = user.Id, SubmittedAt = now
        };
        var savedAnswers = answers.Select(x => new Answer
        {
            Id = Guid.NewGuid(), SubmissionId = submission.Id,
            QuestionCode = x.QuestionCode, Value = x.Value.GetRawText()
        }).ToArray();
        var baseValues = values.Select(x => new ObjectBaseValue
        {
            Id = Guid.NewGuid(), ProtectedObjectId = objectId, BaseValueCode = x.Key,
            Value = x.Value, UpdatedAt = now
        }).ToArray();
        var score = new SecurityScore
        {
            Id = Guid.NewGuid(), ProtectedObjectId = objectId,
            Value = AssessmentCalculations.CalculateScore(catalog.BaseValues, values), CalculatedAt = now
        };
        await repository.SaveSubmissionAsync(submission, savedAnswers, values, score, ct);
        return new AssessmentSnapshot(submission, savedAnswers, baseValues, score);
    }
}
