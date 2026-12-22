using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class RussianTests
{
    [TestMethod]
    public void PolitiesHaveDistinctNonzeroValues()
    {
        var values = Enum.GetValues<RussianPolityNames>();
        Assert.AreEqual(12, values.Length);
        Assert.AreEqual(values.Length, values.Distinct().Count());
        Assert.IsFalse(Enum.IsDefined((RussianPolityNames)0));
        Assert.IsFalse(Enum.IsDefined((RussianPolityNames)0x20));
        Assert.AreEqual(0x10, (int)RussianPolityNames.EarlyRus);
        Assert.AreEqual(0x11, (int)RussianPolityNames.KyivanRus);
        Assert.AreEqual(0x21, (int)RussianPolityNames.Polotsk);
        Assert.AreEqual(0x22, (int)RussianPolityNames.VladimirSuzdal);
        Assert.AreEqual(0x23, (int)RussianPolityNames.GaliciaVolhynia);
        Assert.AreEqual(0x30, (int)RussianPolityNames.Moscow);
        Assert.AreEqual(0x31, (int)RussianPolityNames.TsardomOfRussia);
        Assert.AreEqual(0x32, (int)RussianPolityNames.RussianEmpire);
        Assert.AreEqual(0x40, (int)RussianPolityNames.RussianRepublic);
        Assert.AreEqual(0x50, (int)RussianPolityNames.SovietUnion);
        Assert.AreEqual(0x51, (int)RussianPolityNames.RussianSFSR);
        Assert.AreEqual(0x60, (int)RussianPolityNames.RussianFederation);
    }

    [TestMethod]
    public void DynastiesPreserveValuesDatesNamesAndPolities()
    {
        (RussianDynastyNames Name, int Value, int Start, int? End, string English, RussianPolityNames[] Polities)[] cases =
        [
            (RussianDynastyNames.Rurikid, 0x101, 862, 1598, "Rurikid dynasty", [RussianPolityNames.EarlyRus, RussianPolityNames.KyivanRus, RussianPolityNames.Polotsk, RussianPolityNames.VladimirSuzdal, RussianPolityNames.GaliciaVolhynia, RussianPolityNames.Moscow, RussianPolityNames.TsardomOfRussia]),
            (RussianDynastyNames.MasovianPiast, 0x201, 1325, 1340, "Masovian Piasts", [RussianPolityNames.GaliciaVolhynia]),
            (RussianDynastyNames.Godunov, 0x301, 1598, 1605, "House of Godunov", [RussianPolityNames.TsardomOfRussia]),
            (RussianDynastyNames.Shuisky, 0x302, 1606, 1610, "House of Shuisky", [RussianPolityNames.TsardomOfRussia]),
            (RussianDynastyNames.Romanov, 0x401, 1613, 1762, "House of Romanov", [RussianPolityNames.TsardomOfRussia, RussianPolityNames.RussianEmpire]),
            (RussianDynastyNames.HolsteinGottorpRomanov, 0x402, 1762, 1917, "House of Holstein-Gottorp-Romanov", [RussianPolityNames.RussianEmpire]),
        ];
        var values = Enum.GetValues<RussianDynastyNames>();
        Assert.IsFalse(Enum.IsDefined((RussianDynastyNames)0));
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
            foreach (var designation in new[] { info.HistoriographicalDesignationUkrainian, info.HistoriographicalDesignationBelarusian, info.HistoriographicalDesignationPolish })
                Assert.IsFalse(string.IsNullOrWhiteSpace(designation), name.ToString());
            var concurrent = new RussianDynastyInfo[32];
            Parallel.For(0, concurrent.Length, i => concurrent[i] = name.GetDynasty());
            Assert.IsTrue(concurrent.All(item => ReferenceEquals(info, item)), name.ToString());
            Assert.AreSame(info, Dynasties.GetDynasty(name));
        }
        Assert.ThrowsExactly<NotSupportedException>(() => ((RussianDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((RussianDynastyNames)0xFFFF).GetDynasty());
    }

    [TestMethod]
    public void NamesFollowUiCultureAndFallBackToExistingLanguages()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            foreach (var name in Enum.GetValues<RussianDynastyNames>())
            {
                var russian = name.GetDynasty();
                BaseEuropeDynastyInfo info = russian;
                foreach (var (culture, expected) in new[]
                {
                    ("uk-UA", russian.HistoriographicalDesignationUkrainian),
                    ("be-BY", russian.HistoriographicalDesignationBelarusian),
                    ("pl-PL", russian.HistoriographicalDesignationPolish),
                    ("ru-RU", russian.HistoriographicalDesignationRussian),
                    ("en-GB", russian.HistoriographicalDesignationEnglish),
                    ("fr-FR", russian.HistoriographicalDesignationFrench),
                    ("zh-CN", russian.HistoriographicalDesignationChinese),
                    ("es-ES", russian.HistoriographicalDesignationLatin),
                })
                {
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
                    Assert.AreEqual(expected, info.HistoriographicalDesignation, $"{name}: {culture}");
                }
            }
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("uk-UA");
            Assert.AreEqual("династія Рюриковичів", RussianDynastyNames.Rurikid.GetDynasty().HistoriographicalDesignation);
            Assert.AreEqual("Julio-Claudian dynasty", RomanDynastyNames.JulioClaudian.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("be-BY");
            Assert.AreEqual("дынастыя Рурыкавічаў", RussianDynastyNames.Rurikid.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("pl-PL");
            Assert.AreEqual("Piastowie mazowieccy", RussianDynastyNames.MasovianPiast.GetDynasty().HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void ConstructorRetainsNamesAndCopiesPolities()
    {
        RussianPolityNames[] input = [RussianPolityNames.KyivanRus];
        var info = new RussianDynastyInfo("latin", "greek", "english", "french", "german", "italian", "russian", "chinese", "ukrainian", "belarusian", "polish", 1, null, input);
        input[0] = RussianPolityNames.Moscow;
        Assert.AreEqual(RussianPolityNames.KyivanRus, info.Polities[0]);
        Assert.AreEqual("russian", info.HistoriographicalDesignationRussian);
        Assert.AreEqual("ukrainian", info.HistoriographicalDesignationUkrainian);
        Assert.AreEqual("belarusian", info.HistoriographicalDesignationBelarusian);
        Assert.AreEqual("polish", info.HistoriographicalDesignationPolish);
        Assert.IsNull(info.EndYear);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<RussianPolityNames>)info.Polities)[0] = RussianPolityNames.Moscow);
        Assert.ThrowsExactly<ArgumentNullException>(() => new RussianDynastyInfo("l", "g", "e", "f", "d", "i", "r", "c", "u", "b", "p", 1, 2, null!));
    }
}
