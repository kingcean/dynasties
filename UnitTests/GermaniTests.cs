using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class GermaniTests
{
    [TestMethod]
    public void GermaniEnumsReserveZeroAndGroupDistinctKingdoms()
    {
        Assert.IsFalse(Enum.IsDefined((GermaniPolityNames)0));
        Assert.IsFalse(Enum.IsDefined((GermaniDynastyNames)0));
        var polities = Enum.GetValues<GermaniPolityNames>();
        var dynasties = Enum.GetValues<GermaniDynastyNames>();
        Assert.AreEqual(polities.Length, polities.Distinct().Count());
        Assert.AreEqual(dynasties.Length, dynasties.Distinct().Count());
        Assert.AreEqual(0x10, (int)GermaniPolityNames.FrankishKingdom);
        Assert.AreEqual(0x11, (int)GermaniPolityNames.WestFrancia);
        Assert.AreEqual(0x12, (int)GermaniPolityNames.MiddleFrancia);
        Assert.AreEqual(0x13, (int)GermaniPolityNames.EastFrancia);
        Assert.AreEqual(0x20, (int)GermaniPolityNames.VisigothicKingdom);
        Assert.AreEqual(0x30, (int)GermaniPolityNames.OstrogothicKingdom);
        Assert.AreEqual(0x40, (int)GermaniPolityNames.VandalKingdom);
        Assert.AreEqual(0x50, (int)GermaniPolityNames.SuebicKingdom);
        Assert.AreEqual(0x60, (int)GermaniPolityNames.BurgundianKingdom);
        Assert.AreEqual(0x70, (int)GermaniPolityNames.LombardKingdom);
        Assert.AreEqual(0x80, (int)GermaniPolityNames.Kent);
        Assert.AreEqual(0x89, (int)GermaniPolityNames.AngloSaxonEngland);
        Assert.AreEqual(0x90, (int)GermaniPolityNames.GepidKingdom);
        Assert.AreEqual(0x101, (int)GermaniDynastyNames.Merovingian);
        Assert.AreEqual(0x102, (int)GermaniDynastyNames.Carolingian);
        Assert.IsTrue(dynasties.All(value => (int)value is >= 0x101 and <= 0x3FF));
    }

    [TestMethod]
    public void GermanicDynastiesPreserveRecordedSpansAndKingdoms()
    {
        (GermaniDynastyNames Name, int Value, int Start, int End, string English, GermaniPolityNames[] Polities)[] cases =
        [
            (GermaniDynastyNames.Robertian, 0x111, 888, 987, "Robertian dynasty", [GermaniPolityNames.WestFrancia]),
            (GermaniDynastyNames.Balt, 0x211, 418, 531, "Balt dynasty", [GermaniPolityNames.VisigothicKingdom]),
            (GermaniDynastyNames.Leovigild, 0x212, 568, 603, "Family of Leovigild", [GermaniPolityNames.VisigothicKingdom]),
            (GermaniDynastyNames.Amal, 0x221, 493, 536, "Amal dynasty", [GermaniPolityNames.OstrogothicKingdom, GermaniPolityNames.VisigothicKingdom]),
            (GermaniDynastyNames.Hasding, 0x231, 439, 534, "Hasding dynasty", [GermaniPolityNames.VandalKingdom]),
            (GermaniDynastyNames.Hermeric, 0x241, 409, 456, "Family of Hermeric", [GermaniPolityNames.SuebicKingdom]),
            (GermaniDynastyNames.Gibichung, 0x251, 443, 534, "Gibichung dynasty", [GermaniPolityNames.BurgundianKingdom]),
            (GermaniDynastyNames.Gausian, 0x261, 568, 572, "Gausian dynasty", [GermaniPolityNames.LombardKingdom]),
            (GermaniDynastyNames.Cleph, 0x262, 572, 590, "House of Cleph", [GermaniPolityNames.LombardKingdom]),
            (GermaniDynastyNames.Agilolfing, 0x263, 616, 712, "Agilolfing dynasty", [GermaniPolityNames.LombardKingdom]),
            (GermaniDynastyNames.Harodingian, 0x264, 636, 653, "Harodingian dynasty", [GermaniPolityNames.LombardKingdom]),
            (GermaniDynastyNames.Ansprand, 0x265, 712, 744, "Family of Ansprand", [GermaniPolityNames.LombardKingdom]),
            (GermaniDynastyNames.Pemmo, 0x266, 744, 756, "Family of Pemmo", [GermaniPolityNames.LombardKingdom]),
            (GermaniDynastyNames.Oiscingas, 0x301, 488, 764, "Oiscingas dynasty", [GermaniPolityNames.Kent]),
            (GermaniDynastyNames.Sledd, 0x321, 587, 825, "House of Sledd", [GermaniPolityNames.Essex]),
            (GermaniDynastyNames.Wuffingas, 0x331, 571, 749, "Wuffingas dynasty", [GermaniPolityNames.EastAnglia]),
            (GermaniDynastyNames.HouseOfWessex, 0x341, 519, 1066, "House of Wessex", [GermaniPolityNames.Wessex, GermaniPolityNames.Kent, GermaniPolityNames.Sussex, GermaniPolityNames.Essex, GermaniPolityNames.AngloSaxonEngland]),
            (GermaniDynastyNames.Iclingas, 0x351, 626, 796, "Iclingas dynasty", [GermaniPolityNames.Mercia]),
            (GermaniDynastyNames.HouseOfIda, 0x371, 547, 705, "House of Ida", [GermaniPolityNames.Bernicia, GermaniPolityNames.Northumbria, GermaniPolityNames.Deira]),
            (GermaniDynastyNames.HouseOfAella, 0x381, 560, 651, "House of Ælla of Deira", [GermaniPolityNames.Deira, GermaniPolityNames.Northumbria]),
            (GermaniDynastyNames.HouseOfDenmark, 0x391, 1013, 1042, "House of Denmark", [GermaniPolityNames.AngloSaxonEngland]),
            (GermaniDynastyNames.Thurisind, 0x271, 548, 567, "Family of Thurisind", [GermaniPolityNames.GepidKingdom]),
        ];

        foreach (var (name, value, start, end, english, polities) in cases)
        {
            var info = name.GetDynasty();
            Assert.AreEqual(value, (int)name, name.ToString());
            Assert.AreEqual(start, info.StartYear, name.ToString());
            Assert.AreEqual(end, info.EndYear, name.ToString());
            Assert.AreEqual(english, info.HistoriographicalDesignationEnglish, name.ToString());
            CollectionAssert.AreEqual(polities, info.Polities.ToArray(), name.ToString());
            var concurrent = new GermaniDynastyInfo[32];
            Parallel.For(0, concurrent.Length, i => concurrent[i] = name.GetDynasty());
            Assert.IsTrue(concurrent.All(item => ReferenceEquals(info, item)), name.ToString());
        }
        Assert.AreEqual(Enum.GetValues<GermaniDynastyNames>().Length - 2, cases.Length);
    }
}
