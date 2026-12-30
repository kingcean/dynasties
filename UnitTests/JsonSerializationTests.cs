using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Trivial.Text;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class JsonSerializationTests
{
    [TestMethod]
    [DataRow("建元", -140, -135)]
    [DataRow("大足", 701, 701)]
    [DataRow("至正", 1341, 1370)]
    [DataRow("Reign \"title\"\n", 2020, null)]
    public void ReignTitleJsonContainsItsNameAndFullDateRange(string name, int start, int? end)
    {
        IJsonObjectHost title = new ReignTitleInfo(name, start, end);
        using var json = JsonDocument.Parse(title.ToJson().ToString());
        AssertPeriod(json.RootElement, name, start, end);
    }

    [TestMethod]
    public void ReignTitleJsonIsAnIndependentSnapshot()
    {
        var title = new ReignTitleInfo<WuZhouReignTitles>(WuZhouReignTitles.Shenlong, "神龙", 705, 707);
        var first = title.ToJson();
        first.SetValue("title", "Changed JSON");
        title.Name = "Changed model";
        using var second = JsonDocument.Parse(title.ToJson().ToString());
        AssertPeriod(second.RootElement, "Changed model", 705, 707);
        Assert.AreEqual(WuZhouReignTitles.Shenlong, title.Key);
        using var snapshot = JsonDocument.Parse(first.ToString());
        Assert.AreEqual("Changed JSON", snapshot.RootElement.GetProperty("title").GetString());
    }

    [TestMethod]
    public void DynastyJsonSupportsBceOpenEndedDatesAndOptionalNames()
    {
        var period = new SinosphereDynastiesPeriodInfo("时期", "Period", -200);
        var dynasty = new SinosphereDynastyInfo("王朝", "Dynasty", string.Empty, -150, [period]);
        using var json = JsonDocument.Parse(dynasty.ToJson().ToString());
        var obj = json.RootElement;
        Assert.AreEqual(-150, obj.GetProperty("startYear").GetInt32());
        Assert.IsFalse(obj.TryGetProperty("endYear", out _));
        Assert.IsFalse(obj.TryGetProperty("officialName", out _));
        Assert.IsFalse(obj.TryGetProperty("reignTitles", out _));
        Assert.AreEqual("王朝", obj.GetProperty("title#zh").GetString());
        Assert.AreEqual("Dynasty", obj.GetProperty("title#en").GetString());
        var periods = obj.GetProperty("periods");
        Assert.AreEqual(1, periods.GetArrayLength());
        Assert.AreEqual(JsonValueKind.Object, periods[0].ValueKind);
        Assert.AreEqual(-200, periods[0].GetProperty("startYear").GetInt32());
        Assert.IsFalse(periods[0].TryGetProperty("endYear", out _));

        using var ended = JsonDocument.Parse(new SinosphereDynastyInfo("王朝", "Dynasty", "国号", -150, -100, []).ToJson().ToString());
        Assert.AreEqual(-100, ended.RootElement.GetProperty("endYear").GetInt32());
        Assert.AreEqual("国号", ended.RootElement.GetProperty("officialName").GetString());
        Assert.AreEqual(0, ended.RootElement.GetProperty("periods").GetArrayLength());
    }

    [TestMethod]
    [DataRow("zh-CN", "武周")]
    [DataRow("en-US", "Wu Zhou")]
    [DataRow("ko-KR", "무주")]
    [DataRow("mn-MN", "У Жоу")]
    [DataRow("th-TH", "ราชวงศ์อู่โจว")]
    [DataRow("vi-VN", "Võ Chu")]
    [DataRow("ja-JP", "武周")]
    [DataRow("ru-RU", "У Чжоу")]
    public void DynastyJsonSelectsUiLanguageAndIncludesRegisteredNames(string culture, string expected)
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            using var json = JsonDocument.Parse(Dynasties.WuZhou.ToJson().ToString());
            var obj = json.RootElement;
            AssertPeriod(obj, expected, 690, 705);
            Assert.AreEqual("周", obj.GetProperty("officialName").GetString());
            foreach (var (language, name) in new (string, string)[]
            {
                ("zh", "武周"), ("en", "Wu Zhou"), ("ko", "무주"), ("mn", "У Жоу"),
                ("th", "ราชวงศ์อู่โจว"), ("vi", "Võ Chu"), ("ja", "武周"), ("ru", "У Чжоу"),
            })
                Assert.AreEqual(name, obj.GetProperty($"title#{language}").GetString());
            var periods = obj.GetProperty("periods");
            Assert.AreEqual(1, periods.GetArrayLength());
            Assert.AreEqual("唐", periods[0].GetProperty("title#zh").GetString());
            Assert.AreEqual(14, obj.GetProperty("reignTitles").GetArrayLength());
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    [DataRow("zh-CN", "韩语时期", "越南语时期")]
    [DataRow("en-US", "Korean period", "Vietnamese period")]
    [DataRow("ko-KR", "한국 시대", "越南语时期")]
    [DataRow("vi-VN", "韩语时期", "Thời kỳ Việt Nam")]
    [DataRow("fr-FR", "Korean period", "Thời kỳ Việt Nam")]
    public void PeriodJsonAndNestedPeriodsUseTheirOwnLocalizedNames(string culture, string koreanTitle, string vietnameseTitle)
    {
        var korean = new KoreanDynastiesPeriodInfo("한국 시대", "韩语时期", "Korean period", 100, 200);
        var vietnamese = new VietnameseDynastiesPeriodInfo("Thời kỳ Việt Nam", "越南语时期", "Vietnamese period", 300, 400);
        var dynasty = new SinosphereDynastyInfo("王朝", "Dynasty", "国号", 100, 400, [korean, vietnamese]);
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            using var ko = JsonDocument.Parse(korean.ToJson().ToString());
            using var vi = JsonDocument.Parse(vietnamese.ToJson().ToString());
            AssertPeriod(ko.RootElement, koreanTitle, 100, 200);
            Assert.AreEqual("한국 시대", ko.RootElement.GetProperty("title#ko").GetString());
            AssertPeriod(vi.RootElement, vietnameseTitle, 300, 400);
            Assert.AreEqual("Thời kỳ Việt Nam", vi.RootElement.GetProperty("title#vi").GetString());
            Assert.AreEqual("Thời kỳ Việt Nam", vi.RootElement.GetProperty("title#fr").GetString());
            using var json = JsonDocument.Parse(dynasty.ToJson().ToString());
            var periods = json.RootElement.GetProperty("periods");
            Assert.AreEqual(2, periods.GetArrayLength());
            AssertPeriod(periods[0], koreanTitle, 100, 200);
            AssertPeriod(periods[1], vietnameseTitle, 300, 400);
            Assert.AreEqual("한국 시대", periods[0].GetProperty("title#ko").GetString());
            Assert.AreEqual("Thời kỳ Việt Nam", periods[1].GetProperty("title#vi").GetString());
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    [DataRow("ko-KR", "조선", "越南王朝")]
    [DataRow("vi-VN", "朝鲜", "Nhà Việt")]
    [DataRow("fr-FR", "Joseon", "Nhà Việt")]
    [DataRow("en-US", "Joseon", "Vietnamese dynasty")]
    public void KoreanAndVietnameseDynastyJsonContainsNativeNames(string culture, string koreanTitle, string vietnameseTitle)
    {
        var korean = new KoreanDynastyInfo("조선", "朝鲜", "Joseon", "朝鲜", 1392, 1910, []);
        var vietnamese = new VietnameseDynastyInfo("Nhà Việt", "越南王朝", "Vietnamese dynasty", "大越", 100, 200, []);
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            using var ko = JsonDocument.Parse(korean.ToJson().ToString());
            using var vi = JsonDocument.Parse(vietnamese.ToJson().ToString());
            AssertPeriod(ko.RootElement, koreanTitle, 1392, 1910);
            Assert.AreEqual("조선", ko.RootElement.GetProperty("title#ko").GetString());
            AssertPeriod(vi.RootElement, vietnameseTitle, 100, 200);
            Assert.AreEqual("Nhà Việt", vi.RootElement.GetProperty("title#vi").GetString());
            Assert.AreEqual("Nhà Việt", vi.RootElement.GetProperty("title#fr").GetString());
            Assert.AreEqual("大越", vi.RootElement.GetProperty("officialName").GetString());
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void EveryTypedDynastyJsonExportsItsEntireReignTitleCatalog()
    {
        var properties = typeof(Dynasties).GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(property => property.PropertyType.GetInterfaces().Any(type =>
                type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReignTitleFactory<>)))
            .ToArray();
        Assert.IsTrue(properties.Length > 0);
        foreach (var property in properties)
        {
            var dynasty = (BaseDynastyInfo)property.GetValue(null)!;
            var factoryType = property.PropertyType.GetInterfaces().Single(type =>
                type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReignTitleFactory<>));
            var enumType = factoryType.GetGenericArguments()[0];
            var list = factoryType.GetMethod("GetReignTitles")!;
            var get = factoryType.GetMethod("GetReignTitle", [enumType])!;
            var keys = ((System.Collections.IEnumerable)list.Invoke(dynasty, null)!).Cast<object>().ToArray();
            using var json = JsonDocument.Parse(dynasty.ToJson().ToString());
            var titles = json.RootElement.GetProperty("reignTitles");
            Assert.AreEqual(keys.Length, titles.GetArrayLength(), property.Name);
            for (var i = 0; i < keys.Length; i++)
            {
                var expected = (ReignTitleInfo)get.Invoke(dynasty, [keys[i]])!;
                AssertPeriod(titles[i], expected.Name, expected.StartYear, expected.EndYear);
            }
        }
    }

    [TestMethod]
    public void SpecialDynastyJsonContainsAdditionalOfficialNames()
    {
        var manchukuo = (Dynasties.ManchukuoInfo)Dynasties.GetDynasty(SinosphereDynastyNames.Manchukuo);
        foreach (var dynasty in new SinosphereDynastyInfo[] { Dynasties.Qing, Dynasties.LaterJin, manchukuo })
        {
            using var json = JsonDocument.Parse(dynasty.ToJson().ToString());
            Assert.AreEqual(JsonValueKind.Array, json.RootElement.GetProperty("reignTitles").ValueKind);
            Assert.IsFalse(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("officialName#mnc").GetString()));
            if (dynasty == manchukuo)
                Assert.AreEqual("満洲国", json.RootElement.GetProperty("officialName#ja").GetString());
        }

        var ulus = (MongolUlusInfo)Dynasties.GetDynasty(SinosphereDynastyNames.GoldenHorde);
        using var goldenHorde = JsonDocument.Parse(ulus.ToJson().ToString());
        var obj = goldenHorde.RootElement;
        Assert.AreEqual("金帐汗国", obj.GetProperty("title#zh").GetString());
        Assert.AreEqual("Алтан Орд", obj.GetProperty("title#mn").GetString());
        Assert.AreEqual("اردوی زرین", obj.GetProperty("title#fa").GetString());
        Assert.AreEqual("Jochi Ulus", obj.GetProperty("officialName#en").GetString());
        Assert.AreEqual("Зүчийн улс", obj.GetProperty("officialName#mn").GetString());
        Assert.AreEqual("اُلوسِ جوجی", obj.GetProperty("officialName#fa").GetString());
    }

    [TestMethod]
    public void DynastyJsonReturnsIndependentObjects()
    {
        var dynasty = Dynasties.WuZhou;
        var first = dynasty.ToJson();
        first.SetValue("title#zh", "Changed JSON");
        first.SetValue("periods", new JsonArrayNode());
        first.SetValue("reignTitles", new JsonArrayNode());
        using var second = JsonDocument.Parse(dynasty.ToJson().ToString());
        Assert.AreEqual("武周", second.RootElement.GetProperty("title#zh").GetString());
        Assert.AreEqual(1, second.RootElement.GetProperty("periods").GetArrayLength());
        Assert.AreEqual(14, second.RootElement.GetProperty("reignTitles").GetArrayLength());
        Assert.AreEqual("天授", second.RootElement.GetProperty("reignTitles")[0].GetProperty("title").GetString());
        Assert.AreEqual("武周", dynasty.HistoriographicalDesignationChinese);
    }

    private static void AssertPeriod(JsonElement obj, string title, int start, int? end)
    {
        Assert.AreEqual(JsonValueKind.Object, obj.ValueKind);
        Assert.AreEqual(title, obj.GetProperty("title").GetString());
        Assert.AreEqual(start, obj.GetProperty("startYear").GetInt32());
        if (end.HasValue)
            Assert.AreEqual(end.Value, obj.GetProperty("endYear").GetInt32());
        else
            Assert.IsFalse(obj.TryGetProperty("endYear", out _));
    }
}
