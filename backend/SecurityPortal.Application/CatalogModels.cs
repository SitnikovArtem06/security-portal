using System.Text.Json.Serialization;

namespace SecurityPortal.Application;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum QuestionType { SingleChoice, MultipleChoice, Text, Number }

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BaseValueUnit { Percent, Boolean, Count }

public class QuestionnaireDefinition
{
    public required string Code { get; init; }
    public required Dictionary<string, string> Title { get; init; }
    public required List<QuestionDefinition> Questions { get; init; }
}

public class QuestionDefinition
{
    public required string Code { get; init; }
    public required Dictionary<string, string> Text { get; init; }
    public required QuestionType Type { get; init; }
    public required bool IsRequired { get; init; }
    public string? BaseValueCode { get; init; }
    public required List<OptionDefinition> Options { get; init; }
}

public class OptionDefinition
{
    public required string Code { get; init; }
    public required Dictionary<string, string> Text { get; init; }
    public required decimal Value { get; init; }
}

public class BaseValueDefinition
{
    public required string Code { get; init; }
    public required Dictionary<string, string> Name { get; init; }
    public required BaseValueUnit Unit { get; init; }
    public required decimal Weight { get; init; }
}

public class RoadMapStepDefinition
{
    public required string Code { get; init; }
    public required Dictionary<string, string> Title { get; init; }
    public required Dictionary<string, string> Description { get; init; }
    public required string MeasureType { get; init; }
    public required decimal EstimatedCost { get; init; }
}

public class ServiceTypeDefinition
{
    public required string Type { get; init; }
    public required Dictionary<string, string> Title { get; init; }
    public required Dictionary<string, string> Description { get; init; }
    public required bool HasSteps { get; init; }
    public required bool HasReport { get; init; }
    public required bool HasLinks { get; init; }
    public required bool HasImplementationTable { get; init; }
    public required bool HasBudget { get; init; }
    public required bool IsAvailable { get; init; }
}

public class SecurityCatalog(
    IReadOnlyList<QuestionnaireDefinition> questionnaires,
    IReadOnlyList<BaseValueDefinition> baseValues,
    IReadOnlyList<RoadMapStepDefinition> roadMapSteps,
    IReadOnlyList<ServiceTypeDefinition> serviceTypes)
{
    public IReadOnlyList<QuestionnaireDefinition> Questionnaires { get; } = questionnaires;
    public IReadOnlyList<BaseValueDefinition> BaseValues { get; } = baseValues;
    public IReadOnlyList<RoadMapStepDefinition> RoadMapSteps { get; } = roadMapSteps;
    public IReadOnlyList<ServiceTypeDefinition> ServiceTypes { get; } = serviceTypes;

    public QuestionnaireDefinition GetQuestionnaire(string code) =>
        Questionnaires.FirstOrDefault(x => x.Code == code)
        ?? throw new PortalException(404, "questionnaire_not_found");
}
