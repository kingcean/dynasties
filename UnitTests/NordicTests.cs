using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class NordicTests
{
    [TestMethod]
    public void NordicPolitiesHaveDistinctNonzeroValues()
    {
        var values = Enum.GetValues<NordicPolityNames>();
        Assert.AreEqual(5, values.Length);
        Assert.AreEqual(values.Length, values.Distinct().Count());
        Assert.IsFalse(Enum.IsDefined((NordicPolityNames)0));
        Assert.AreEqual(0x10, (int)NordicPolityNames.Denmark);
        Assert.AreEqual(0x20, (int)NordicPolityNames.Norway);
        Assert.AreEqual(0x30, (int)NordicPolityNames.Sweden);
        Assert.AreEqual(0x40, (int)NordicPolityNames.GrandDuchyOfFinland);
        Assert.AreEqual(0x50, (int)NordicPolityNames.KingdomOfIceland);
    }

    [TestMethod]
    public void DynastiesPreserveValuesDatesNamesAndPolities()
    {
        (NordicDynastyNames Name, int Value, int Start, int? End, string English, NordicPolityNames[] Polities)[] cases =
        [
            (NordicDynastyNames.Jelling, 0x101, 936, 1042, "House of Jelling", [NordicPolityNames.Denmark, NordicPolityNames.Norway]),
            (NordicDynastyNames.Estridsen, 0x102, 1047, 1412, "House of Estridsen", [NordicPolityNames.Denmark, NordicPolityNames.Norway, NordicPolityNames.Sweden]),
            (NordicDynastyNames.Fairhair, 0x201, 872, 970, "Fairhair dynasty", [NordicPolityNames.Norway]),
            (NordicDynastyNames.Hardrada, 0x202, 1015, 1130, "House of Saint Olaf and Harald Hardrada", [NordicPolityNames.Norway, NordicPolityNames.Denmark]),
            (NordicDynastyNames.Gille, 0x203, 1130, 1217, "House of Gille", [NordicPolityNames.Norway]),
            (NordicDynastyNames.Sverre, 0x204, 1184, 1319, "House of Sverre", [NordicPolityNames.Norway]),
            (NordicDynastyNames.Munso, 0x301, 970, 1060, "House of Munsö", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.Stenkil, 0x302, 1060, 1125, "House of Stenkil", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.Sverker, 0x303, 1130, 1222, "House of Sverker", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.Eric, 0x304, 1156, 1250, "House of Eric", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.Bjalbo, 0x305, 1250, 1387, "House of Bjälbo", [NordicPolityNames.Sweden, NordicPolityNames.Norway, NordicPolityNames.Denmark]),
            (NordicDynastyNames.Mecklenburg, 0x306, 1364, 1389, "House of Mecklenburg", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.Griffin, 0x401, 1389, 1442, "House of Griffin", [NordicPolityNames.Norway, NordicPolityNames.Denmark, NordicPolityNames.Sweden]),
            (NordicDynastyNames.PalatinateNeumarkt, 0x402, 1440, 1448, "House of Palatinate-Neumarkt", [NordicPolityNames.Denmark, NordicPolityNames.Sweden, NordicPolityNames.Norway]),
            (NordicDynastyNames.Oldenburg, 0x403, 1448, 1863, "House of Oldenburg", [NordicPolityNames.Denmark, NordicPolityNames.Norway, NordicPolityNames.Sweden]),
            (NordicDynastyNames.Vasa, 0x501, 1523, 1654, "House of Vasa", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.PalatinateZweibrucken, 0x502, 1654, 1720, "House of Palatinate-Zweibrücken", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.Hesse, 0x503, 1720, 1751, "House of Hesse", [NordicPolityNames.Sweden]),
            (NordicDynastyNames.HolsteinGottorp, 0x504, 1751, 1818, "House of Holstein-Gottorp", [NordicPolityNames.Sweden, NordicPolityNames.Norway]),
            (NordicDynastyNames.Bernadotte, 0x505, 1818, null, "House of Bernadotte", [NordicPolityNames.Sweden, NordicPolityNames.Norway]),
            (NordicDynastyNames.Glucksburg, 0x506, 1863, null, "House of Glücksburg", [NordicPolityNames.Denmark, NordicPolityNames.Norway, NordicPolityNames.KingdomOfIceland]),
            (NordicDynastyNames.Romanov, 0x601, 1809, 1917, "House of Romanov", [NordicPolityNames.GrandDuchyOfFinland]),
        ];
        var values = Enum.GetValues<NordicDynastyNames>();
        Assert.IsFalse(Enum.IsDefined((NordicDynastyNames)0));
        Assert.AreEqual(values.Length, values.Distinct().Count());
        CollectionAssert.AreEquivalent(values, cases.Select(x => x.Name).ToArray());
        foreach (var (name, value, start, end, english, polities) in cases)
        {
            var info = name.GetDynasty();
            Assert.AreEqual(value, (int)name, name.ToString());
            Assert.AreEqual(start, info.StartYear, name.ToString());
            Assert.AreEqual(end, info.EndYear, name.ToString());
            Assert.AreEqual(english, info.HistoriographicalDesignationEnglish, name.ToString());
            CollectionAssert.AreEqual(polities, info.Polities.ToArray(), name.ToString());
            Assert.IsTrue(info.Polities.All(Enum.IsDefined));
            Assert.AreEqual(info.Polities.Count, info.Polities.Distinct().Count());
            EuropeanTestAssertions.AssertNames(info);
            foreach (var designation in new[] { info.HistoriographicalDesignationDanish, info.HistoriographicalDesignationNorwegianBokmal, info.HistoriographicalDesignationNorwegianNynorsk, info.HistoriographicalDesignationSwedish, info.HistoriographicalDesignationFinnish, info.HistoriographicalDesignationIcelandic })
                Assert.IsFalse(string.IsNullOrWhiteSpace(designation), name.ToString());
            var concurrent = new NordicDynastyInfo[32];
            Parallel.For(0, concurrent.Length, i => concurrent[i] = name.GetDynasty());
            Assert.IsTrue(concurrent.All(item => ReferenceEquals(info, item)), name.ToString());
            Assert.AreSame(info, Dynasties.GetDynasty(name));
        }
        Assert.ThrowsExactly<NotSupportedException>(() => ((NordicDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((NordicDynastyNames)0xFFFF).GetDynasty());
    }

    [TestMethod]
    public void NamesFollowUiCultureAndFallBackToExistingLanguages()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            foreach (var name in Enum.GetValues<NordicDynastyNames>())
            {
                var nordic = name.GetDynasty();
                BaseEuropeDynastyInfo info = nordic;
                foreach (var (culture, expected) in new[]
                {
                    ("da-DK", nordic.HistoriographicalDesignationDanish),
                    ("nb-NO", nordic.HistoriographicalDesignationNorwegianBokmal),
                    ("nn-NO", nordic.HistoriographicalDesignationNorwegianNynorsk),
                    ("sv-SE", nordic.HistoriographicalDesignationSwedish),
                    ("fi-FI", nordic.HistoriographicalDesignationFinnish),
                    ("is-IS", nordic.HistoriographicalDesignationIcelandic),
                    ("en-GB", nordic.HistoriographicalDesignationEnglish),
                    ("fr-FR", nordic.HistoriographicalDesignationFrench),
                    ("zh-CN", nordic.HistoriographicalDesignationChinese),
                })
                {
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
                    Assert.AreEqual(expected, info.HistoriographicalDesignation, $"{name}: {culture}");
                }
            }
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("nn-NO");
            Assert.AreEqual("Sverreætta", NordicDynastyNames.Sverre.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fi-FI");
            Assert.AreEqual("Romanovien suku", NordicDynastyNames.Romanov.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("sv-SE");
            Assert.AreEqual("Julio-Claudian dynasty", RomanDynastyNames.JulioClaudian.GetDynasty().HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void ConstructorRetainsNamesAndCopiesPolities()
    {
        NordicPolityNames[] input = [NordicPolityNames.Norway];
        var info = new NordicDynastyInfo("latin", "greek", "english", "french", "german", "italian", "russian", "chinese", "danish", "bokmal", "nynorsk", "swedish", "finnish", "icelandic", 1, null, input);
        input[0] = NordicPolityNames.Denmark;
        Assert.AreEqual(NordicPolityNames.Norway, info.Polities[0]);
        Assert.AreEqual("danish", info.HistoriographicalDesignationDanish);
        Assert.AreEqual("bokmal", info.HistoriographicalDesignationNorwegianBokmal);
        Assert.AreEqual("nynorsk", info.HistoriographicalDesignationNorwegianNynorsk);
        Assert.AreEqual("swedish", info.HistoriographicalDesignationSwedish);
        Assert.AreEqual("finnish", info.HistoriographicalDesignationFinnish);
        Assert.AreEqual("icelandic", info.HistoriographicalDesignationIcelandic);
        Assert.IsNull(info.EndYear);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<NordicPolityNames>)info.Polities)[0] = NordicPolityNames.Sweden);
        Assert.ThrowsExactly<ArgumentNullException>(() => new NordicDynastyInfo("l", "g", "e", "f", "d", "i", "r", "c", "da", "nb", "nn", "sv", "fi", "is", 1, 2, null!));

        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("nn");
            Assert.AreEqual("nynorsk", info.HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("nb-NO");
            Assert.AreEqual("bokmal", info.HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("no");
            Assert.AreEqual("bokmal", info.HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }
}
