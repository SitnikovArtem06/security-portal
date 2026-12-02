using System.Text.Json;
using SecurityPortal.Application;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SecurityPortal.Application.Tests;

[TestClass]
public class AssessmentCalculationsTests
{
    [TestMethod]
    public void Score_UsesWeightsAndNormalizesPercent_ExampleFromSpecification()
    {
        var definitions = new[]
        {
            Base("antivirus", BaseValueUnit.Percent, 3),
            Base("edr", BaseValueUnit.Percent, 3),
            Base("soc", BaseValueUnit.Boolean, 2),
            Base("policies", BaseValueUnit.Boolean, 2),
            Base("employees", BaseValueUnit.Count, 0)
        };
        var values = new Dictionary<string, decimal>
        {
            ["antivirus"] = 50, ["edr"] = 0, ["soc"] = 0,
            ["policies"] = 1, ["employees"] = 1000
        };

        Assert.AreEqual(35, AssessmentCalculations.CalculateScore(definitions, values));
    }

    [TestMethod]
    public void Score_RoundsToNearestInteger()
    {
        var definitions = new[] { Base("percent", BaseValueUnit.Percent, 1) };
        var values = new Dictionary<string, decimal> { ["percent"] = 12.5m };

        Assert.AreEqual(13, AssessmentCalculations.CalculateScore(definitions, values));
    }

    [TestMethod]
    public void BaseValues_MapAllAnswerTypesAndCapMultipleChoice()
    {
        var questionnaire = new QuestionnaireDefinition
        {
            Code = "test", Title = Text("Test"),
            Questions =
            [
                Question("count", QuestionType.Number, "count"),
                Question("coverage", QuestionType.SingleChoice, "coverage", Option("half", 50)),
                Question("training", QuestionType.MultipleChoice, "training", Option("a", 60), Option("b", 60)),
                Question("notes", QuestionType.Text, null)
            ]
        };
        var definitions = new[]
        {
            Base("count", BaseValueUnit.Count, 0),
            Base("coverage", BaseValueUnit.Percent, 1),
            Base("training", BaseValueUnit.Percent, 1)
        };
        var answers = new[]
        {
            Input("count", "25"), Input("coverage", "\"half\""),
            Input("training", "[\"a\",\"b\"]"), Input("notes", "\"text\"")
        };

        var values = AssessmentCalculations.CalculateBaseValues(questionnaire, definitions, answers);

        Assert.AreEqual(25m, values["count"]);
        Assert.AreEqual(50m, values["coverage"]);
        Assert.AreEqual(100m, values["training"]);
        Assert.IsFalse(values.ContainsKey("notes"));
    }

    [TestMethod]
    public void BaseValues_MissingRequiredQuestion_IsRejected()
    {
        var questionnaire = OneQuestion(QuestionType.Number, "count");

        var error = Assert.ThrowsExactly<PortalException>(() =>
            AssessmentCalculations.CalculateBaseValues(questionnaire, [Base("count", BaseValueUnit.Count, 0)], []));

        Assert.AreEqual("missing_answer", error.Code);
    }

    [TestMethod]
    public void BaseValues_UnknownOption_IsRejected()
    {
        var questionnaire = OneQuestion(QuestionType.SingleChoice, "coverage", Option("known", 50));

        var error = Assert.ThrowsExactly<PortalException>(() =>
            AssessmentCalculations.CalculateBaseValues(questionnaire,
                [Base("coverage", BaseValueUnit.Percent, 1)], [Input("question", "\"unknown\"")]));

        Assert.AreEqual("invalid_option", error.Code);
    }

    [TestMethod]
    public void BaseValues_DuplicateAnswers_AreRejected()
    {
        var questionnaire = OneQuestion(QuestionType.Number, "count");

        var error = Assert.ThrowsExactly<PortalException>(() =>
            AssessmentCalculations.CalculateBaseValues(questionnaire,
                [Base("count", BaseValueUnit.Count, 0)], [Input("question", "1"), Input("question", "2")]));

        Assert.AreEqual("invalid_answers", error.Code);
    }

    [TestMethod]
    public void BaseValues_NegativeCount_IsRejected()
    {
        var questionnaire = OneQuestion(QuestionType.Number, "count");

        var error = Assert.ThrowsExactly<PortalException>(() =>
            AssessmentCalculations.CalculateBaseValues(questionnaire,
                [Base("count", BaseValueUnit.Count, 0)], [Input("question", "-1")]));

        Assert.AreEqual("invalid_answer_value", error.Code);
    }

    [TestMethod]
    public void BaseValues_NonNumericNumber_IsRejected()
    {
        var questionnaire = OneQuestion(QuestionType.Number, "count");

        var error = Assert.ThrowsExactly<PortalException>(() =>
            AssessmentCalculations.CalculateBaseValues(questionnaire,
                [Base("count", BaseValueUnit.Count, 0)], [Input("question", "\"five\"")]));

        Assert.AreEqual("invalid_answer_value", error.Code);
    }

    private static BaseValueDefinition Base(string code, BaseValueUnit unit, decimal weight) =>
        new() { Code = code, Name = Text(code), Unit = unit, Weight = weight };

    private static OptionDefinition Option(string code, decimal value) =>
        new() { Code = code, Text = Text(code), Value = value };

    private static QuestionDefinition Question(string code, QuestionType type, string? baseValueCode, params OptionDefinition[] options) =>
        new() { Code = code, Text = Text(code), Type = type, IsRequired = true, BaseValueCode = baseValueCode, Options = [.. options] };

    private static QuestionnaireDefinition OneQuestion(QuestionType type, string baseValueCode, params OptionDefinition[] options) =>
        new() { Code = "test", Title = Text("Test"), Questions = [Question("question", type, baseValueCode, options)] };

    private static AnswerInput Input(string code, string json) => new(code, JsonSerializer.Deserialize<JsonElement>(json));

    private static Dictionary<string, string> Text(string value) => new() { ["ru"] = value, ["en"] = value };
}
