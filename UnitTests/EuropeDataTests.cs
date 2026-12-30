using System.Text.Json;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class EuropeDataTests
{
    [TestMethod]
    public void CatalogMatchesAllEuropeanDynastyModels()
    {
        using var document = ReadCatalog();
        var root = document.RootElement;
        CollectionAssert.AreEquivalent(
            new[] { "britain", "roman", "germani", "german", "france", "iberian", "nordic", "russian" },
            root.EnumerateObject().Select(property => property.Name).ToArray());
        AssertGroup(root, "britain", (BritishDynastyNames key) => key.GetDynasty());
        AssertGroup(root, "roman", (RomanDynastyNames key) => key.GetDynasty());
        AssertGroup(root, "germani", (GermaniDynastyNames key) => key.GetDynasty());
        AssertGroup(root, "german", (GermanDynastyNames key) => key.GetDynasty());
        AssertGroup(root, "france", (FrenchDynastyNames key) => key.GetDynasty());
        AssertGroup(root, "iberian", (IberianDynastyNames key) => key.GetDynasty());
        AssertGroup(root, "nordic", (NordicDynastyNames key) => key.GetDynasty());
        AssertGroup(root, "russian", (RussianDynastyNames key) => key.GetDynasty());
    }

    [TestMethod]
    public void CatalogPreservesRepresentativeNamesAndHistoricalRanges()
    {
        using var document = ReadCatalog();
        var root = document.RootElement;
        var wessex = Find(root, "britain", "House of Wessex");
        Assert.AreEqual("Domus Westsaxonum", wessex.GetProperty("titleLatin").GetString());
        Assert.AreEqual("威塞克斯王朝", wessex.GetProperty("title#zh").GetString());
        Assert.AreEqual("Teach Wessex", wessex.GetProperty("title#ga").GetString());
        Assert.AreEqual("Tŷ Wessex", wessex.GetProperty("title#cy").GetString());
        Assert.AreEqual(927, wessex.GetProperty("startYear").GetInt32());
        Assert.AreEqual(1066, wessex.GetProperty("endYear").GetInt32());
        var windsor = Find(root, "britain", "House of Windsor");
        Assert.AreEqual(1917, windsor.GetProperty("startYear").GetInt32());
        Assert.IsFalse(windsor.TryGetProperty("endYear", out _));
        var roman = Find(root, "roman", "Julio-Claudian dynasty");
        Assert.AreEqual(-27, roman.GetProperty("startYear").GetInt32());
        Assert.AreEqual(68, roman.GetProperty("endYear").GetInt32());
        var nasrid = Find(root, "iberian", "Nasrid dynasty");
        Assert.AreEqual("dinastía nazarí", nasrid.GetProperty("title#es").GetString());
        Assert.AreEqual("dinastia nasrida", nasrid.GetProperty("title#pt").GetString());
        var bernadotte = Find(root, "nordic", "House of Bernadotte");
        Assert.AreEqual("Bernadotteätten", bernadotte.GetProperty("title#sv").GetString());
        Assert.AreEqual("huset Bernadotte", bernadotte.GetProperty("title#nb").GetString());
        Assert.AreEqual("huset Bernadotte", bernadotte.GetProperty("title#nn").GetString());
        Assert.IsFalse(bernadotte.TryGetProperty("endYear", out _));
        var rurikid = root.GetProperty("russian").EnumerateArray().Single(item => item.GetProperty("startYear").GetInt32() == 862);
        Assert.IsFalse(string.IsNullOrWhiteSpace(rurikid.GetProperty("title#uk").GetString()));
        Assert.IsFalse(string.IsNullOrWhiteSpace(rurikid.GetProperty("title#be").GetString()));
        Assert.IsFalse(string.IsNullOrWhiteSpace(rurikid.GetProperty("title#pl").GetString()));
    }

    private static void AssertGroup<T>(JsonElement root, string group, Func<T, BaseEuropeDynastyInfo> get)
        where T : struct, Enum
    {
        var entries = root.GetProperty(group);
        var names = Enum.GetValues<T>();
        Assert.AreEqual(names.Length, entries.GetArrayLength(), group);
        for (var i = 0; i < names.Length; i++)
        {
            var model = get(names[i]);
            var entry = entries[i];
            var context = $"{group}.{names[i]}";
            var expected = new Dictionary<string, string>
            {
                ["title"] = model.HistoriographicalDesignationEnglish,
                ["title#en"] = model.HistoriographicalDesignationEnglish,
                ["title#el"] = model.HistoriographicalDesignationGreek,
                ["title#fr"] = model.HistoriographicalDesignationFrench,
                ["title#de"] = model.HistoriographicalDesignationGerman,
                ["title#it"] = model.HistoriographicalDesignationItalian,
                ["title#ru"] = model.HistoriographicalDesignationRussian,
                ["title#zh"] = model.HistoriographicalDesignationChinese,
                ["titleLatin"] = model.HistoriographicalDesignationLatin,
            };
            if (model is BritishDynastyInfo british)
            {
                expected["title#ga"] = british.HistoriographicalDesignationIrish;
                expected["title#cy"] = british.HistoriographicalDesignationWelsh;
            }
            if (model is IberianDynastyInfo iberian)
            {
                expected["title#es"] = iberian.HistoriographicalDesignationSpanish;
                expected["title#pt"] = iberian.HistoriographicalDesignationPortuguese;
            }
            if (model is NordicDynastyInfo nordic)
            {
                expected["title#da"] = nordic.HistoriographicalDesignationDanish;
                expected["title#nb"] = nordic.HistoriographicalDesignationNorwegianBokmal;
                expected["title#nn"] = nordic.HistoriographicalDesignationNorwegianNynorsk;
                expected["title#sv"] = nordic.HistoriographicalDesignationSwedish;
                expected["title#fi"] = nordic.HistoriographicalDesignationFinnish;
                expected["title#is"] = nordic.HistoriographicalDesignationIcelandic;
            }
            if (model is RussianDynastyInfo russian)
            {
                expected["title#uk"] = russian.HistoriographicalDesignationUkrainian;
                expected["title#be"] = russian.HistoriographicalDesignationBelarusian;
                expected["title#pl"] = russian.HistoriographicalDesignationPolish;
            }
            foreach (var (field, value) in expected)
                Assert.AreEqual(value, entry.GetProperty(field).GetString(), $"{context}.{field}");
            Assert.AreEqual(model.StartYear, entry.GetProperty("startYear").GetInt32(), context);
            if (model.EndYear.HasValue)
                Assert.AreEqual(model.EndYear.Value, entry.GetProperty("endYear").GetInt32(), context);
            else
                Assert.IsFalse(entry.TryGetProperty("endYear", out _), context);
            Assert.AreEqual(expected.Count + 1 + (model.EndYear.HasValue ? 1 : 0), entry.EnumerateObject().Count(), context);
        }
    }

    private static JsonElement Find(JsonElement root, string group, string title)
        => root.GetProperty(group).EnumerateArray().Single(entry => entry.GetProperty("title").GetString() == title);

    private static JsonDocument ReadCatalog()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var path = Path.Combine(directory.FullName, "assets", "info", "europe.json");
            if (File.Exists(path)) return JsonDocument.Parse(File.ReadAllText(path));
        }

        throw new FileNotFoundException("Could not find assets\\info\\europe.json in a parent directory.");
    }
}
