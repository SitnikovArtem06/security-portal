using SecurityPortal.Application;
using SecurityPortal.Application.Ports;
using SecurityPortal.Domain;
using Microsoft.EntityFrameworkCore;

namespace SecurityPortal.Infrastructure;

public class AssessmentRepository(PortalDbContext db) : IAssessmentRepository
{
    public async Task<AssessmentSnapshot> LoadAssessmentAsync(Guid objectId, CancellationToken ct)
    {
        var submission = await db.QuestionnaireSubmissions.AsNoTracking()
            .Where(x => x.ProtectedObjectId == objectId)
            .OrderByDescending(x => x.SubmittedAt).ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);
        List<Answer> answers = submission is null ? [] : await db.Answers.AsNoTracking()
            .Where(x => x.SubmissionId == submission.Id).OrderBy(x => x.QuestionCode).ToListAsync(ct);
        var values = await db.ObjectBaseValues.AsNoTracking()
            .Where(x => x.ProtectedObjectId == objectId).OrderBy(x => x.BaseValueCode).ToListAsync(ct);
        var score = await db.SecurityScores.AsNoTracking()
            .Where(x => x.ProtectedObjectId == objectId)
            .OrderByDescending(x => x.CalculatedAt).ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);
        return new AssessmentSnapshot(submission, answers, values, score);
    }

    public async Task<IReadOnlyDictionary<Guid, int>> GetCurrentScoresAsync(IReadOnlyList<Guid> objectIds, CancellationToken ct)
    {
        if (objectIds.Count == 0) return new Dictionary<Guid, int>();
        var rows = await db.SecurityScores.AsNoTracking()
            .Where(x => objectIds.Contains(x.ProtectedObjectId))
            .OrderByDescending(x => x.CalculatedAt).ThenByDescending(x => x.Id)
            .ToListAsync(ct);
        return rows.GroupBy(x => x.ProtectedObjectId).ToDictionary(x => x.Key, x => x.First().Value);
    }

    public async Task SaveSubmissionAsync(QuestionnaireSubmission submission, IReadOnlyList<Answer> answers,
        IReadOnlyDictionary<string, decimal> baseValues, SecurityScore score, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        db.QuestionnaireSubmissions.Add(submission);
        db.Answers.AddRange(answers);
        var current = await db.ObjectBaseValues
            .Where(x => x.ProtectedObjectId == submission.ProtectedObjectId).ToListAsync(ct);
        var byCode = current.ToDictionary(x => x.BaseValueCode, StringComparer.Ordinal);
        foreach (var (code, value) in baseValues)
        {
            if (byCode.TryGetValue(code, out var row))
            {
                row.Value = value;
                row.UpdatedAt = score.CalculatedAt;
            }
            else
                db.ObjectBaseValues.Add(new ObjectBaseValue
                {
                    Id = Guid.NewGuid(), ProtectedObjectId = submission.ProtectedObjectId,
                    BaseValueCode = code, Value = value, UpdatedAt = score.CalculatedAt
                });
        }
        db.SecurityScores.Add(score);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}
