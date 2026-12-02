using System.Text.Json;
using System.Text.Json.Serialization;
using SecurityPortal.Application;
using SecurityPortal.Domain;

namespace SecurityPortal.Infrastructure;

public static class CatalogLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static SecurityCatalog Load(string directory)
    {
        var baseValues = Read<List<BaseValueDefinition>>(Path.Combine(directory, "base-values.json"));
        var steps = Read<List<RoadMapStepDefinition>>(Path.Combine(directory, "roadmap-steps.json"));
        var serviceTypes = Read<List<ServiceTypeDefinition>>(Path.Combine(directory, "service-types.json"));
        var questionnaireDirectory = Path.Combine(directory, "questionnaires");
        if (!Directory.Exists(questionnaireDirectory))
            throw new InvalidDataException($"Catalog directory is missing: {questionnaireDirectory}");
        var questionnaires = Directory.GetFiles(questionnaireDirectory, "*.json")
            .OrderBy(x => x, StringComparer.Ordinal)
            .Select(Read<QuestionnaireDefinition>).ToList();
        Validate(directory, questionnaires, baseValues, steps, serviceTypes);
        return new SecurityCatalog(questionnaires, baseValues, steps, serviceTypes);
    }

    private static T Read<T>(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions)
                ?? throw new InvalidDataException($"Catalog is empty: {path}");
        }
        catch (Exception ex) when (ex is IOException or JsonException or NotSupportedException)
        {
            throw new InvalidDataException($"Cannot load catalog {path}: {ex.Message}", ex);
        }
    }

    private static void Validate(string directory,
        List<QuestionnaireDefinition> questionnaires,
        List<BaseValueDefinition> baseValues,
        List<RoadMapStepDefinition> steps,
        List<ServiceTypeDefinition> serviceTypes)
    {
        if (baseValues.Any(x => x is null) || questionnaires.Any(x => x is null) ||
            steps.Any(x => x is null) || serviceTypes.Any(x => x is null))
            throw new InvalidDataException($"Null catalog item in {directory}");
        Unique(baseValues.Select(x => x.Code), "base value");
        Unique(questionnaires.Select(x => x.Code), "questionnaire");
        Unique(steps.Select(x => x.Code), "road map step");
        Unique(serviceTypes.Select(x => x.Type), "service type");
        if (questionnaires.Count == 0 || baseValues.Count == 0 || steps.Count == 0 || serviceTypes.Count == 0)
            throw new InvalidDataException($"Catalogs must not be empty: {directory}");
        foreach (var value in baseValues)
        {
            Localized(value.Name, $"base value {value.Code}");
            if (!Enum.IsDefined(value.Unit) || value.Weight < 0 ||
                (value.Unit == BaseValueUnit.Count && value.Weight != 0))
                throw new InvalidDataException($"Invalid unit or weight for base value {value.Code}");
        }
        var baseCodes = baseValues.Select(x => x.Code).ToHashSet(StringComparer.Ordinal);
        foreach (var questionnaire in questionnaires)
        {
            Localized(questionnaire.Title, $"questionnaire {questionnaire.Code}");
            if (questionnaire.Questions is null || questionnaire.Questions.Any(x => x is null))
                throw new InvalidDataException($"Missing question in questionnaire {questionnaire.Code}");
            Unique(questionnaire.Questions.Select(x => x.Code), $"question in {questionnaire.Code}");
            var usedBaseCodes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var question in questionnaire.Questions)
            {
                Localized(question.Text, $"question {question.Code}");
                if (!Enum.IsDefined(question.Type))
                    throw new InvalidDataException($"Invalid type for question {question.Code}");
                if (question.Options is null || question.Options.Any(x => x is null))
                    throw new InvalidDataException($"Missing option list in question {question.Code}");
                if (question.BaseValueCode is not null &&
                    (!baseCodes.Contains(question.BaseValueCode) || !usedBaseCodes.Add(question.BaseValueCode)))
                    throw new InvalidDataException($"Invalid or repeated BaseValueCode in question {question.Code}");
                if (question.Type == QuestionType.Text && question.BaseValueCode is not null)
                    throw new InvalidDataException($"Text question {question.Code} cannot set a base value");
                if (question.Type is QuestionType.Number or QuestionType.Text)
                {
                    if (question.Options.Count != 0)
                        throw new InvalidDataException($"Question {question.Code} cannot have options");
                }
                else
                {
                    if (question.Options.Count == 0)
                        throw new InvalidDataException($"Question {question.Code} needs options");
                    Unique(question.Options.Select(x => x.Code), $"option in {question.Code}");
                    foreach (var option in question.Options)
                    {
                        Localized(option.Text, $"option {option.Code} in {question.Code}");
                        if (option.Value < 0)
                            throw new InvalidDataException($"Negative option value in {question.Code}");
                    }
                }
            }
        }
        foreach (var step in steps)
        {
            Localized(step.Title, $"road map step {step.Code}");
            Localized(step.Description, $"road map step {step.Code}");
            if (step.MeasureType is not ("Technical" or "Organizational" or "Legal") || step.EstimatedCost < 0)
                throw new InvalidDataException($"Invalid road map step {step.Code}");
        }
        foreach (var type in serviceTypes)
        {
            Localized(type.Title, $"service type {type.Type}");
            Localized(type.Description, $"service type {type.Type}");
            if (!Enum.TryParse<ServiceType>(type.Type, false, out var parsed) ||
                !Enum.IsDefined(parsed) || parsed.ToString() != type.Type)
                throw new InvalidDataException($"Unknown service type {type.Type}");
        }
    }

    private static void Unique(IEnumerable<string> codes, string kind)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var code in codes)
            if (string.IsNullOrWhiteSpace(code) || !seen.Add(code))
                throw new InvalidDataException($"Missing or duplicate {kind} code: {code}");
    }

    private static void Localized(Dictionary<string, string>? text, string source)
    {
        if (text is null || !text.TryGetValue("ru", out var russian) || string.IsNullOrWhiteSpace(russian))
            throw new InvalidDataException($"Missing ru text for {source}");
    }
}
