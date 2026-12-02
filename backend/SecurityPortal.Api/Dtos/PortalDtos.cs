using System.Text.Json;
using SecurityPortal.Application;
using SecurityPortal.Domain;

namespace SecurityPortal.Api.Dtos;

public record DevLoginRequest(string UserKey);
public record LoginResponse(string Token);
public record LocaleRequest(string Locale);
public record CreateObjectRequest(string Name, string Kind, string? Description);
public record SubmissionRequest(string QuestionnaireCode, AnswerRequest[] Answers);
public record AnswerRequest(string QuestionCode, JsonElement Value);
public record MeResponse(Guid Id, Guid? OrganizationId, string FullName, string Email, string Role, string PreferredLocale);

public record OrganizationResponse(Guid Id, string Name, string? Inn, string? Region, DateTimeOffset CreatedAt)
{
    public static OrganizationResponse From(Organization value) =>
        new(value.Id, value.Name, value.Inn, value.Region, value.CreatedAt);
}

public record ProtectedObjectResponse(Guid Id, Guid OrganizationId, string Name, string Kind,
    string? Description, DateTimeOffset CreatedAt, int? Score)
{
    public static ProtectedObjectResponse From(ProtectedObject value, int? score = null) =>
        new(value.Id, value.OrganizationId, value.Name, value.Kind.ToString(), value.Description, value.CreatedAt, score);
}

public record AssessmentResponse(string? QuestionnaireCode, DateTimeOffset? SubmittedAt,
    IReadOnlyList<AnswerResponse> Answers, IReadOnlyList<BaseValueResponse> BaseValues, int? Score)
{
    public static AssessmentResponse From(AssessmentSnapshot value) =>
        new(value.Submission?.QuestionnaireCode, value.Submission?.SubmittedAt,
            value.Answers.Select(x => new AnswerResponse(x.QuestionCode, JsonSerializer.Deserialize<JsonElement>(x.Value))).ToArray(),
            value.BaseValues.Select(x => new BaseValueResponse(x.BaseValueCode, x.Value)).ToArray(), value.Score?.Value);
}

public record AnswerResponse(string QuestionCode, JsonElement Value);
public record BaseValueResponse(string BaseValueCode, decimal Value);
