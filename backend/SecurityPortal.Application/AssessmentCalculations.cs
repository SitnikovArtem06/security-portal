using System.Text.Json;

namespace SecurityPortal.Application;

public record AnswerInput(string QuestionCode, JsonElement Value);

public static class AssessmentCalculations
{
    public static IReadOnlyDictionary<string, decimal> CalculateBaseValues(
        QuestionnaireDefinition questionnaire,
        IReadOnlyList<BaseValueDefinition> definitions,
        IReadOnlyList<AnswerInput> answers)
    {
        var answerMap = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        var questionMap = questionnaire.Questions.ToDictionary(x => x.Code, StringComparer.Ordinal);
        foreach (var answer in answers)
        {
            if (!questionMap.ContainsKey(answer.QuestionCode) || !answerMap.TryAdd(answer.QuestionCode, answer.Value))
                throw new PortalException(400, "invalid_answers");
        }

        var definitionsByCode = definitions.ToDictionary(x => x.Code, StringComparer.Ordinal);
        var values = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var question in questionnaire.Questions)
        {
            if (!answerMap.TryGetValue(question.Code, out var answer))
            {
                if (question.IsRequired) throw new PortalException(400, "missing_answer");
                continue;
            }

            decimal? value = question.Type switch
            {
                QuestionType.Number => ReadNumber(answer),
                QuestionType.SingleChoice => ReadSingleChoice(question, answer),
                QuestionType.MultipleChoice => ReadMultipleChoice(question, answer),
                QuestionType.Text => ReadText(answer, question.IsRequired),
                _ => throw new PortalException(400, "invalid_answers")
            };
            if (value is null || question.BaseValueCode is null) continue;
            var definition = definitionsByCode[question.BaseValueCode];
            var maximum = definition.Unit switch
            {
                BaseValueUnit.Percent => 100m,
                BaseValueUnit.Boolean => 1m,
                _ => decimal.MaxValue
            };
            if (question.Type == QuestionType.MultipleChoice) value = Math.Min(value.Value, maximum);
            if (value < 0 || value > maximum) throw new PortalException(400, "invalid_answer_value");
            values.Add(question.BaseValueCode, value.Value);
        }
        return values;
    }

    public static int CalculateScore(
        IReadOnlyList<BaseValueDefinition> definitions,
        IReadOnlyDictionary<string, decimal> values)
    {
        var weighted = definitions.Where(x => x.Weight > 0).ToArray();
        var totalWeight = weighted.Sum(x => x.Weight);
        if (totalWeight == 0) throw new InvalidOperationException("No weighted base values in catalog.");
        var sum = weighted.Sum(definition =>
        {
            var value = values.GetValueOrDefault(definition.Code);
            return definition.Weight * (definition.Unit == BaseValueUnit.Percent ? value / 100m : value);
        });
        return Math.Clamp((int)Math.Round(100m * sum / totalWeight, 0, MidpointRounding.AwayFromZero), 0, 100);
    }

    private static decimal ReadNumber(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetDecimal(out var number))
            throw new PortalException(400, "invalid_answer_value");
        return number;
    }

    private static decimal ReadSingleChoice(QuestionDefinition question, JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.String) throw new PortalException(400, "invalid_answer_value");
        var option = question.Options.FirstOrDefault(x => x.Code == value.GetString());
        return option?.Value ?? throw new PortalException(400, "invalid_option");
    }

    private static decimal ReadMultipleChoice(QuestionDefinition question, JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Array) throw new PortalException(400, "invalid_answer_value");
        var selected = new HashSet<string>(StringComparer.Ordinal);
        decimal total = 0;
        foreach (var item in value.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String) throw new PortalException(400, "invalid_answer_value");
            var code = item.GetString()!;
            if (!selected.Add(code)) throw new PortalException(400, "invalid_answers");
            var option = question.Options.FirstOrDefault(x => x.Code == code)
                ?? throw new PortalException(400, "invalid_option");
            total += option.Value;
        }
        if (question.IsRequired && selected.Count == 0) throw new PortalException(400, "missing_answer");
        return total;
    }

    private static decimal? ReadText(JsonElement value, bool required)
    {
        if (value.ValueKind != JsonValueKind.String) throw new PortalException(400, "invalid_answer_value");
        if (required && string.IsNullOrWhiteSpace(value.GetString()))
            throw new PortalException(400, "missing_answer");
        return null;
    }
}
