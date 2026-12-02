using SecurityPortal.Api.Auth;
using SecurityPortal.Api.Dtos;
using SecurityPortal.Application;

namespace SecurityPortal.Api.Handlers;

public static class AssessmentHandlers
{
    public static void MapAssessmentEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/catalog/questionnaires/{code}", async (string code, HttpContext http,
            PortalService portal, AssessmentService assessments, CancellationToken ct) =>
            assessments.GetQuestionnaire(await CurrentUser.GetAsync(http, portal, ct), code))
            .WithName("GetQuestionnaire").WithTags("Catalogs").Produces<QuestionnaireDefinition>();

        api.MapGet("/catalog/base-values", async (HttpContext http, PortalService portal,
            AssessmentService assessments, CancellationToken ct) =>
            assessments.GetBaseValues(await CurrentUser.GetAsync(http, portal, ct)))
            .WithName("GetBaseValues").WithTags("Catalogs").Produces<BaseValueDefinition[]>();

        api.MapGet("/objects/{id:guid}/assessment", async (Guid id, HttpContext http, PortalService portal,
            AssessmentService assessments, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, portal, ct);
            return AssessmentResponse.From(await assessments.GetAsync(user, id, ct));
        }).WithName("GetObjectAssessment").WithTags("Assessment").Produces<AssessmentResponse>();

        api.MapPost("/objects/{id:guid}/submissions", async (Guid id, SubmissionRequest request, HttpContext http,
            PortalService portal, AssessmentService assessments, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, portal, ct);
            var inputs = (request.Answers ?? []).Select(x => new AnswerInput(x.QuestionCode, x.Value)).ToArray();
            return AssessmentResponse.From(await assessments.SubmitAsync(user, id, request.QuestionnaireCode, inputs, ct));
        }).WithName("SubmitQuestionnaire").WithTags("Assessment").Produces<AssessmentResponse>();
    }
}
