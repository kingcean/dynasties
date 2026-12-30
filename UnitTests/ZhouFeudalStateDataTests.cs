using System.Globalization;
using System.Text.Json;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class ZhouFeudalStateDataTests
{
    [TestMethod]
    public void ZhouFeudalStateCatalogMatchesAllFactoryRecords()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("zh-CN");
            using var document = ReadCatalog();
            var states = document.RootElement.GetProperty("feudalState").GetProperty("zhou");
            var names = Enum.GetValues<ZhouFeudalStateNames>();
            Assert.AreEqual(names.Length, states.GetArrayLength());
            var keys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < names.Length; i++)
            {
                var name = names[i];
                var info = Dynasties.GetFeudalState(name);
                var key = JsonNamingPolicy.CamelCase.ConvertName(name.ToString());
                var actual = states[i];
                Assert.IsTrue(keys.Add(key), $"Duplicate feudal-state key {key}.");
                Assert.AreEqual(key, actual.GetProperty("key").GetString());
                Assert.AreEqual(info.HistoriographicalDesignationChinese, actual.GetProperty("title").GetString());
                Assert.AreEqual(info.HistoriographicalDesignationChinese, actual.GetProperty("title#zh").GetString());
                Assert.AreEqual(info.HistoriographicalDesignationEnglish, actual.GetProperty("title#en").GetString());
                Assert.AreEqual(info.OfficialName, actual.GetProperty("officialName").GetString());
                Assert.AreEqual(info.StartYear, actual.GetProperty("startYear").GetInt32());
                Assert.AreEqual(info.EndYear, actual.GetProperty("endYear").GetInt32());

                var periods = actual.GetProperty("period");
                Assert.AreEqual(1, periods.GetArrayLength());
                Assert.AreEqual("imperialChina", periods[0].GetProperty("scope").GetString());
                Assert.AreEqual("zhou", periods[0].GetProperty("key").GetString());
                Assert.AreEqual(2, periods[0].EnumerateObject().Count());

                var phases = info.ZhouPeriods.Select(value => JsonNamingPolicy.CamelCase.ConvertName(value.ToString())).ToArray();
                CollectionAssert.AreEqual(phases, actual.GetProperty("zhouPeriods").EnumerateArray().Select(value => value.GetString()).ToArray(), key);
                Assert.AreEqual(9, actual.EnumerateObject().Count(), key);
            }
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    private static JsonDocument ReadCatalog()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var path = Path.Combine(directory.FullName, "assets", "info", "sinosphere.json");
            if (File.Exists(path)) return JsonDocument.Parse(File.ReadAllText(path));
        }

        throw new FileNotFoundException("Could not find assets\\info\\sinosphere.json in a parent directory.");
    }
}
