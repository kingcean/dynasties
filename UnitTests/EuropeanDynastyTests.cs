using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class EuropeanDynastyTests
{
    [TestMethod]
    public void EveryEuropeanDynastyHasCachedNamesDatesAndPolities()
    {
        foreach (var name in Enum.GetValues<RomanDynastyNames>())
        {
            var info = name.GetDynasty();
            Assert.AreSame(info, Dynasties.GetDynasty(name));
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationEnglish), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationLatin), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationGreek), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationFrench), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationGerman), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationItalian), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationRussian), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationChinese), name.ToString());
            Assert.IsTrue(info.StartYear != 0 && info.EndYear >= info.StartYear, name.ToString());
            Assert.IsTrue(info.Polities.Count > 0 && info.Polities.All(Enum.IsDefined), name.ToString());
        }

        foreach (var name in Enum.GetValues<GermaniDynastyNames>())
        {
            var info = name.GetDynasty();
            Assert.AreSame(info, Dynasties.GetDynasty(name));
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationEnglish), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationLatin), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationGreek), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationFrench), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationGerman), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationItalian), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationRussian), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationChinese), name.ToString());
            Assert.IsTrue(info.StartYear > 0 && info.EndYear >= info.StartYear, name.ToString());
            Assert.IsTrue(info.Polities.Count > 0 && info.Polities.All(Enum.IsDefined), name.ToString());
        }

        Assert.ThrowsExactly<NotSupportedException>(() => ((RomanDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((RomanDynastyNames)0xFFFF).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((GermaniDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((GermaniDynastyNames)0xFFFF).GetDynasty());
    }

    [TestMethod]
    public void EuropeanDynastyLookupsPreserveDatesPolitiesAndLocalizedNames()
    {
        var roman = RomanDynastyNames.JulioClaudian.GetDynasty();
        Assert.AreEqual(-27, roman.StartYear);
        Assert.AreEqual(68, roman.EndYear);
        CollectionAssert.AreEqual(new[] { RomanPolityNames.RomanEmpire }, roman.Polities.ToArray());
        var palaeologan = RomanDynastyNames.Palaiologos.GetDynasty();
        Assert.AreEqual(1259, palaeologan.StartYear);
        CollectionAssert.AreEqual(new[] { RomanPolityNames.EmpireOfNicaea, RomanPolityNames.ByzantineEmpire }, palaeologan.Polities.ToArray());
        var carolingian = GermaniDynastyNames.Carolingian.GetDynasty();
        Assert.AreEqual(751, carolingian.StartYear);
        Assert.AreEqual(987, carolingian.EndYear);
        CollectionAssert.AreEqual(new[] { GermaniPolityNames.FrankishKingdom, GermaniPolityNames.WestFrancia, GermaniPolityNames.MiddleFrancia, GermaniPolityNames.EastFrancia }, carolingian.Polities.ToArray());
        var original = System.Globalization.CultureInfo.CurrentUICulture;
        try
        {
            foreach (var (culture, expected) in new[]
            {
                ("en-US", "Julio-Claudian dynasty"), ("es-ES", "Dynastia Iulio-Claudia"),
                ("el-GR", "Ιουλιοκλαυδιανή δυναστεία"), ("fr-FR", "dynastie julio-claudienne"),
                ("de-DE", "julisch-claudische Dynastie"), ("it-IT", "dinastia giulio-claudia"),
                ("ru-RU", "династия Юлиев — Клавдиев"), ("zh-CN", "儒略-克劳狄王朝"),
            })
            {
                System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(culture);
                Assert.AreEqual(expected, roman.HistoriographicalDesignation, culture);
            }

            System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
            Assert.AreEqual("Dynastie der Karolinger", carolingian.HistoriographicalDesignation);
            System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("zh-CN");
            Assert.AreEqual("加洛林王朝", carolingian.HistoriographicalDesignation);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void EuropeanDynastyConstructorsPreserveInputsAndCopyPolities()
    {
        RomanPolityNames[] polities = [RomanPolityNames.RomanEmpire];
        var info = new RomanDynastyInfo("latin", "greek", "english", "french", "german", "italian", "russian", "chinese", -27, 68, polities);
        polities[0] = RomanPolityNames.LatinEmpire;
        Assert.AreEqual("latin", info.HistoriographicalDesignationLatin);
        Assert.AreEqual("greek", info.HistoriographicalDesignationGreek);
        Assert.AreEqual("english", info.HistoriographicalDesignationEnglish);
        Assert.AreEqual(-27, info.StartYear);
        Assert.AreEqual(68, info.EndYear);
        Assert.AreEqual(RomanPolityNames.RomanEmpire, info.Polities[0]);
        Assert.ThrowsExactly<ArgumentNullException>(() => new GermaniDynastyInfo("l", "g", "e", "f", "d", "i", "r", "c", 1, 2, null!));
    }

    [TestMethod]
    public void EuropeanDynastyLookupsReturnSameInstancesConcurrently()
    {
        var romans = new RomanDynastyInfo[100];
        var germanic = new GermaniDynastyInfo[100];
        Parallel.For(0, romans.Length, i =>
        {
            romans[i] = RomanDynastyNames.Gordian.GetDynasty();
            germanic[i] = GermaniDynastyNames.Merovingian.GetDynasty();
        });
        Assert.IsTrue(romans.All(info => ReferenceEquals(romans[0], info)));
        Assert.IsTrue(germanic.All(info => ReferenceEquals(germanic[0], info)));
    }

    [TestMethod]
    public void DynastyInformationCopiesPolitiesAndPreservesLocalizedNames()
    {
        GermanPolityNames[] germanPolities = [GermanPolityNames.GermanEmpire];
        BritishPolityNames[] britishPolities = [BritishPolityNames.England];
        var german = new GermanDynastyInfo("latin", "greek", "english", "french", "german", "italian", "russian", "chinese", 1, 2, germanPolities);
        var british = new BritishDynastyInfo("latin", "greek", "english", "french", "german", "italian", "russian", "chinese", "irish", "welsh", 1, null, britishPolities);
        germanPolities[0] = GermanPolityNames.HolyRomanEmpire;
        britishPolities[0] = BritishPolityNames.Scotland;
        Assert.AreEqual(GermanPolityNames.GermanEmpire, german.Polities[0]);
        Assert.AreEqual(BritishPolityNames.England, british.Polities[0]);
        Assert.AreEqual("latin", german.HistoriographicalDesignationLatin);
        Assert.AreEqual("greek", british.HistoriographicalDesignationGreek);
        Assert.AreEqual("irish", british.HistoriographicalDesignationIrish);
        Assert.AreEqual("welsh", british.HistoriographicalDesignationWelsh);
        Assert.IsNull(british.EndYear);
        Assert.ThrowsExactly<ArgumentNullException>(() => new GermanDynastyInfo("l", "g", "e", "f", "d", "i", "r", "c", 1, 2, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new BritishDynastyInfo("l", "g", "e", "f", "d", "i", "r", "c", "ga", "cy", 1, 2, null!));

        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-DE");
            Assert.AreEqual("Haus Hohenzollern", GermanDynastyNames.Hohenzollern.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("zh-CN");
            Assert.AreEqual("温莎王朝", BritishDynastyNames.Windsor.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-GB");
            Assert.AreEqual("House of Windsor", BritishDynastyNames.Windsor.GetDynasty().HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void PolityEnumsReserveZeroAndHaveDistinctValues()
    {
        var french = Enum.GetValues<FrenchPolityNames>();
        var iberian = Enum.GetValues<IberianPolityNames>();
        Assert.IsFalse(Enum.IsDefined((FrenchPolityNames)0));
        Assert.IsFalse(Enum.IsDefined((IberianPolityNames)0));
        Assert.AreEqual(french.Length, french.Distinct().Count());
        Assert.AreEqual(iberian.Length, iberian.Distinct().Count());
    }

    [TestMethod]
    public void InformationCopiesPolitiesAndSelectsUiLanguage()
    {
        FrenchPolityNames[] france = [FrenchPolityNames.KingdomOfFrance];
        IberianPolityNames[] iberia = [IberianPolityNames.Portugal];
        var french = new FrenchDynastyInfo("latin", "greek", "english", "french", "german", "italian", "russian", "chinese", 1, 2, france);
        var iberian = new IberianDynastyInfo("latin", "greek", "english", "french", "german", "italian", "russian", "chinese", "spanish", "portuguese", 1, null, iberia);
        france[0] = FrenchPolityNames.FirstFrenchEmpire;
        iberia[0] = IberianPolityNames.Spain;
        Assert.AreEqual(FrenchPolityNames.KingdomOfFrance, french.Polities[0]);
        Assert.AreEqual(IberianPolityNames.Portugal, iberian.Polities[0]);
        Assert.AreEqual("spanish", iberian.HistoriographicalDesignationSpanish);
        Assert.AreEqual("portuguese", iberian.HistoriographicalDesignationPortuguese);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<FrenchPolityNames>)french.Polities)[0] = FrenchPolityNames.FirstFrenchEmpire);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<IberianPolityNames>)iberian.Polities)[0] = IberianPolityNames.Spain);
        Assert.ThrowsExactly<ArgumentNullException>(() => new FrenchDynastyInfo("l", "g", "e", "f", "d", "i", "r", "c", 1, 2, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new IberianDynastyInfo("l", "g", "e", "f", "d", "i", "r", "c", "es", "pt", 1, 2, null!));
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
            Assert.AreEqual("maison de Valois", FrenchDynastyNames.Valois.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("zh-CN");
            Assert.AreEqual("纳斯里德王朝", IberianDynastyNames.Nasrid.GetDynasty().HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-GB");
            Assert.AreEqual("Spanish House of Bourbon", IberianDynastyNames.Bourbon.GetDynasty().HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }
}
