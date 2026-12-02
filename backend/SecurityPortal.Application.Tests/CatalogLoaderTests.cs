using System.Text.Json.Nodes;
using SecurityPortal.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SecurityPortal.Application.Tests;

[TestClass]
public class CatalogLoaderTests
{
    [TestMethod]
    public void ShippedCatalog_LoadsWithTenQuestionsAndFourTypes()
    {
        var catalog = CatalogLoader.Load(Path.Combine(AppContext.BaseDirectory, "Catalogs"));

        Assert.AreEqual(10, catalog.GetQuestionnaire("infrastructure").Questions.Count);
        Assert.AreEqual(9, catalog.BaseValues.Count);
        Assert.AreEqual(5, catalog.RoadMapSteps.Count);
        Assert.AreEqual(6, catalog.ServiceTypes.Count);
    }

    [TestMethod]
    public void MissingRussianText_PreventsStartup()
    {
        WithCatalogCopy(directory =>
        {
            var path = Path.Combine(directory, "base-values.json");
            var json = JsonNode.Parse(File.ReadAllText(path))!;
            json.AsArray()[0]!["name"]!.AsObject().Remove("ru");
            File.WriteAllText(path, json.ToJsonString());

            var error = Assert.ThrowsExactly<InvalidDataException>(() => CatalogLoader.Load(directory));
            StringAssert.Contains(error.Message, "Missing ru text");
        });
    }

    [TestMethod]
    public void UnknownBaseValueReference_PreventsStartup()
    {
        WithCatalogCopy(directory =>
        {
            var path = Path.Combine(directory, "questionnaires", "infrastructure.json");
            var json = JsonNode.Parse(File.ReadAllText(path))!;
            json["questions"]![0]!["baseValueCode"] = "unknown";
            File.WriteAllText(path, json.ToJsonString());

            var error = Assert.ThrowsExactly<InvalidDataException>(() => CatalogLoader.Load(directory));
            StringAssert.Contains(error.Message, "BaseValueCode");
        });
    }

    [TestMethod]
    public void MissingQuestionType_PreventsStartup()
    {
        WithCatalogCopy(directory =>
        {
            var path = Path.Combine(directory, "questionnaires", "infrastructure.json");
            var json = JsonNode.Parse(File.ReadAllText(path))!;
            json["questions"]![0]!.AsObject().Remove("type");
            File.WriteAllText(path, json.ToJsonString());

            var error = Assert.ThrowsExactly<InvalidDataException>(() => CatalogLoader.Load(directory));
            StringAssert.Contains(error.Message, "type");
        });
    }

    [TestMethod]
    public void UnknownServiceType_PreventsStartup()
    {
        WithCatalogCopy(directory =>
        {
            var path = Path.Combine(directory, "service-types.json");
            var json = JsonNode.Parse(File.ReadAllText(path))!;
            json.AsArray()[0]!["type"] = "UnknownService";
            File.WriteAllText(path, json.ToJsonString());

            var error = Assert.ThrowsExactly<InvalidDataException>(() => CatalogLoader.Load(directory));
            StringAssert.Contains(error.Message, "Unknown service type");
        });
    }

    private static void WithCatalogCopy(Action<string> action)
    {
        var source = Path.Combine(AppContext.BaseDirectory, "Catalogs");
        var directory = Path.Combine(Path.GetTempPath(), "security-portal-catalog-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(directory, "questionnaires"));
        try
        {
            foreach (var file in Directory.GetFiles(source, "*.json"))
                File.Copy(file, Path.Combine(directory, Path.GetFileName(file)));
            foreach (var file in Directory.GetFiles(Path.Combine(source, "questionnaires"), "*.json"))
                File.Copy(file, Path.Combine(directory, "questionnaires", Path.GetFileName(file)));
            action(directory);
        }
        finally
        {
            var tempRoot = Path.GetFullPath(Path.GetTempPath());
            if (!Path.GetFullPath(directory).StartsWith(tempRoot, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Test directory escaped the temporary root.");
            Directory.Delete(directory, recursive: true);
        }
    }
}
