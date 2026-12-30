using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class SinosphereDataTests
{
    [TestMethod]
    public void PeriodCatalogMatchesTheSinosphereCollections()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("zh-CN");
            using var document = ReadCatalog();
            var periods = document.RootElement.GetProperty("periods");
            var collections = GetPeriodCollections();
            CollectionAssert.AreEquivalent(collections.Select(item => item.Scope).ToArray(), periods.EnumerateObject().Select(item => item.Name).ToArray());
            foreach (var (scope, collection) in collections)
            {
                var actual = periods.GetProperty(scope);
                var properties = collection.GetType().GetProperties();
                Assert.AreEqual(properties.Length, actual.GetArrayLength(), scope);
                var keys = new HashSet<string>(StringComparer.Ordinal);
                for (var i = 0; i < properties.Length; i++)
                {
                    var property = properties[i];
                    var key = JsonNamingPolicy.CamelCase.ConvertName(property.Name);
                    Assert.IsTrue(keys.Add(key), $"Duplicate key {scope}.{key}.");
                    var period = (SinosphereDynastiesPeriodInfo)property.GetValue(collection)!;
                    var actualNode = JsonNode.Parse(actual[i].GetRawText())!.AsObject();
                    Assert.AreEqual(key, actualNode["key"]!.GetValue<string>());
                    actualNode.Remove("key");
                    var expectedNode = JsonNode.Parse(period.ToJson().ToString());
                    Assert.IsTrue(JsonNode.DeepEquals(expectedNode, actualNode), $"Unexpected period data for {scope}.{key}.");
                }
            }
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void DynastyCatalogMatchesModelsAndEveryPeriodReferenceResolves()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("zh-CN");
            using var document = ReadCatalog();
            var references = new Dictionary<SinosphereDynastiesPeriodInfo, (string Scope, string Key)>(ReferenceEqualityComparer.Instance);
            foreach (var (scope, collection) in GetPeriodCollections())
            {
                foreach (var property in collection.GetType().GetProperties())
                {
                    var period = (SinosphereDynastiesPeriodInfo)property.GetValue(collection)!;
                    references.Add(period, (scope, JsonNamingPolicy.CamelCase.ConvertName(property.Name)));
                }
            }

            var dynasties = document.RootElement.GetProperty("dynasties");
            var names = Enum.GetValues<SinosphereDynastyNames>();
            Assert.AreEqual(names.Length, dynasties.GetArrayLength());
            for (var i = 0; i < names.Length; i++)
            {
                var dynasty = Dynasties.GetDynasty(names[i]);
                var actual = dynasties[i];
                var periods = actual.GetProperty("period");
                Assert.AreEqual(dynasty.Periods.Count, periods.GetArrayLength(), names[i].ToString());
                for (var j = 0; j < dynasty.Periods.Count; j++)
                {
                    Assert.IsTrue(references.TryGetValue(dynasty.Periods[j], out var expected), names[i].ToString());
                    Assert.AreEqual(expected.Scope, periods[j].GetProperty("scope").GetString(), names[i].ToString());
                    Assert.AreEqual(expected.Key, periods[j].GetProperty("key").GetString(), names[i].ToString());
                    Assert.AreEqual(2, periods[j].EnumerateObject().Count());
                }

                var actualNode = JsonNode.Parse(actual.GetRawText())!.AsObject();
                actualNode.Remove("period");
                var expectedNode = JsonNode.Parse(dynasty.ToJson().ToString())!.AsObject();
                expectedNode.Remove("periods");
                Assert.IsTrue(JsonNode.DeepEquals(expectedNode, actualNode), $"Unexpected dynasty data for {names[i]}.");
            }
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void CatalogContainsRepresentativeHistoricalAndCrossBoundaryData()
    {
        using var document = ReadCatalog();
        var root = document.RootElement;
        var periods = root.GetProperty("periods");
        var prc = periods.GetProperty("postImperialChina").EnumerateArray().Single(item => item.GetProperty("key").GetString() == "prc");
        Assert.AreEqual(1949, prc.GetProperty("startYear").GetInt32());
        Assert.IsFalse(prc.TryGetProperty("endYear", out _));
        var korea = periods.GetProperty("korea").EnumerateArray().Single(item => item.GetProperty("key").GetString() == "joseon");
        Assert.AreEqual("조선", korea.GetProperty("title#ko").GetString());
        var vietnam = periods.GetProperty("vietnam").EnumerateArray().Single(item => item.GetProperty("key").GetString() == "independence");
        Assert.AreEqual("Thời kỳ độc lập tự chủ", vietnam.GetProperty("title#vi").GetString());

        var dynasties = root.GetProperty("dynasties");
        var tang = FindDynasty(dynasties, "唐");
        var wuZhou = FindDynasty(dynasties, "武周");
        var yuan = FindDynasty(dynasties, "元");
        var northernYuan = FindDynasty(dynasties, "北元");
        Assert.AreEqual(75, tang.GetProperty("reignTitles").GetArrayLength());
        Assert.AreEqual(14, wuZhou.GetProperty("reignTitles").GetArrayLength());
        AssertReign(tang, "大足", 701, 701);
        AssertReign(wuZhou, "大足", 701, 701);
        AssertReign(tang, "神龙", 705, 707);
        AssertReign(wuZhou, "神龙", 705, 707);
        Assert.AreEqual(16, yuan.GetProperty("reignTitles").GetArrayLength());
        Assert.AreEqual(3, northernYuan.GetProperty("reignTitles").GetArrayLength());
        AssertReign(yuan, "至正", 1341, 1370);
        AssertReign(northernYuan, "至正", 1341, 1370);
        Assert.IsFalse(yuan.GetProperty("reignTitles").EnumerateArray().Any(item => item.GetProperty("title").GetString() == "宣光"));
        var goldenHorde = FindDynasty(dynasties, "金帐汗国");
        Assert.AreEqual("اُلوسِ جوجی", goldenHorde.GetProperty("officialName#fa").GetString());
        var manchukuo = FindDynasty(dynasties, "伪满洲国");
        Assert.AreEqual("満洲国", manchukuo.GetProperty("officialName#ja").GetString());
        Assert.AreEqual("ᠮᠠᠨᠵᡠ ᡤᡠᡵᡠ", manchukuo.GetProperty("officialName#mnc").GetString());
        var nguyen = FindDynasty(dynasties, "阮朝");
        Assert.AreEqual("Nhà Nguyễn", nguyen.GetProperty("title#vi").GetString());
        AssertReign(nguyen, "保大", 1926, 1945);
    }

    private static JsonElement FindDynasty(JsonElement dynasties, string chineseName)
        => dynasties.EnumerateArray().Single(item => item.GetProperty("title#zh").GetString() == chineseName);

    private static void AssertReign(JsonElement dynasty, string title, int start, int end)
    {
        var reign = dynasty.GetProperty("reignTitles").EnumerateArray().Single(item => item.GetProperty("title").GetString() == title);
        Assert.AreEqual(start, reign.GetProperty("startYear").GetInt32());
        Assert.AreEqual(end, reign.GetProperty("endYear").GetInt32());
    }

    private static (string Scope, object Collection)[] GetPeriodCollections() =>
    [
        ("imperialChina", Dynasties.ImperialChinaPeriods),
        ("postImperialChina", Dynasties.PostImperialChinaPeriods),
        ("korea", Dynasties.KoreanPeriods),
        ("vietnam", Dynasties.VietnamesePeriods),
    ];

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
