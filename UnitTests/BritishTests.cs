using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class BritishTests
{
    [TestMethod]
    public void BritishPolitiesReserveZeroAndHaveDistinctValues()
    {
        Assert.IsFalse(Enum.IsDefined((BritishPolityNames)0));
        var values = Enum.GetValues<BritishPolityNames>();
        Assert.AreEqual(5, values.Length);
        Assert.AreEqual(values.Length, values.Distinct().Count());
        Assert.AreEqual(0x11, (int)BritishPolityNames.England);
        Assert.AreEqual(0x12, (int)BritishPolityNames.Scotland);
        Assert.IsFalse(Enum.IsDefined((BritishPolityNames)0x13));
        Assert.AreEqual(0x14, (int)BritishPolityNames.Irelan);
        Assert.AreEqual(0x20, (int)BritishPolityNames.Britain);
        Assert.AreEqual(0x30, (int)BritishPolityNames.UK);
    }

    [TestMethod]
    public void BritishDynastiesPreserveValuesDatesAndPolities()
    {
        (BritishDynastyNames Name, int Value, int Start, int? End, string English, BritishPolityNames[] Polities)[] cases =
        [
            (BritishDynastyNames.Wessex, 0x101, 927, 1066, "House of Wessex", [BritishPolityNames.England]),
            (BritishDynastyNames.Denmark, 0x102, 1013, 1042, "House of Denmark", [BritishPolityNames.England]),
            (BritishDynastyNames.Godwin, 0x103, 1066, 1066, "House of Godwin", [BritishPolityNames.England]),
            (BritishDynastyNames.Normandy, 0x104, 1066, 1135, "House of Normandy", [BritishPolityNames.England]),
            (BritishDynastyNames.Blois, 0x105, 1135, 1154, "House of Blois", [BritishPolityNames.England]),
            (BritishDynastyNames.Plantagenet, 0x106, 1154, 1399, "House of Plantagenet", [BritishPolityNames.England]),
            (BritishDynastyNames.Lancaster, 0x107, 1399, 1471, "House of Lancaster", [BritishPolityNames.England]),
            (BritishDynastyNames.York, 0x108, 1461, 1485, "House of York", [BritishPolityNames.England]),
            (BritishDynastyNames.Tudor, 0x109, 1485, 1603, "House of Tudor", [BritishPolityNames.England, BritishPolityNames.Irelan]),
            (BritishDynastyNames.Alpin, 0x200, 843, 1034, "House of Alpin", [BritishPolityNames.Scotland]),
            (BritishDynastyNames.Dunkeld, 0x201, 1034, 1290, "House of Dunkeld", [BritishPolityNames.Scotland]),
            (BritishDynastyNames.Moray, 0x204, 1040, 1058, "House of Moray", [BritishPolityNames.Scotland]),
            (BritishDynastyNames.Balliol, 0x202, 1292, 1296, "House of Balliol", [BritishPolityNames.Scotland]),
            (BritishDynastyNames.Bruce, 0x203, 1306, 1371, "House of Bruce", [BritishPolityNames.Scotland]),
            (BritishDynastyNames.Stuart, 0x301, 1371, 1714, "House of Stuart", [BritishPolityNames.Scotland, BritishPolityNames.England, BritishPolityNames.Irelan, BritishPolityNames.Britain]),
            (BritishDynastyNames.OrangeNassau, 0x302, 1689, 1702, "House of Orange-Nassau", [BritishPolityNames.England, BritishPolityNames.Scotland, BritishPolityNames.Irelan]),
            (BritishDynastyNames.Hanover, 0x303, 1714, 1901, "House of Hanover", [BritishPolityNames.Britain, BritishPolityNames.UK]),
            (BritishDynastyNames.SaxeCoburgGotha, 0x304, 1901, 1917, "House of Saxe-Coburg and Gotha", [BritishPolityNames.UK]),
            (BritishDynastyNames.Windsor, 0x305, 1917, null, "House of Windsor", [BritishPolityNames.UK]),
        ];
        var values = Enum.GetValues<BritishDynastyNames>();
        Assert.IsFalse(Enum.IsDefined((BritishDynastyNames)0));
        Assert.AreEqual(values.Length, values.Distinct().Count());
        CollectionAssert.AreEquivalent(values, cases.Select(item => item.Name).ToArray());
        foreach (var (name, value, start, end, english, polities) in cases)
        {
            var info = name.GetDynasty();
            Assert.AreEqual(value, (int)name, name.ToString());
            Assert.AreEqual(start, info.StartYear, name.ToString());
            Assert.AreEqual(end, info.EndYear, name.ToString());
            Assert.AreEqual(english, info.HistoriographicalDesignationEnglish, name.ToString());
            CollectionAssert.AreEqual(polities, info.Polities.ToArray(), name.ToString());
            Assert.AreEqual(info.Polities.Count, info.Polities.Distinct().Count(), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationIrish), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationWelsh), name.ToString());
            EuropeanTestAssertions.AssertNames(info);
            var parallel = new BritishDynastyInfo[32];
            Parallel.For(0, parallel.Length, i => parallel[i] = name.GetDynasty());
            Assert.IsTrue(parallel.All(item => ReferenceEquals(info, item)), name.ToString());
        }
        Assert.ThrowsExactly<NotSupportedException>(() => ((BritishDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((BritishDynastyNames)0xFFFF).GetDynasty());
    }

    [TestMethod]
    public void BritishNamesSelectIrishAndWelshWithoutChangingOtherLanguages()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            foreach (var name in Enum.GetValues<BritishDynastyNames>())
            {
                BaseEuropeDynastyInfo info = name.GetDynasty();
                var british = name.GetDynasty();
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ga-IE");
                Assert.AreEqual(british.HistoriographicalDesignationIrish, info.HistoriographicalDesignation, name.ToString());
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("cy-GB");
                Assert.AreEqual(british.HistoriographicalDesignationWelsh, info.HistoriographicalDesignation, name.ToString());
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-GB");
                Assert.AreEqual(british.HistoriographicalDesignationEnglish, info.HistoriographicalDesignation, name.ToString());
            }
            var tudor = BritishDynastyNames.Tudor.GetDynasty();
            Assert.AreEqual("Teach na dT\u00FAdarach", tudor.HistoriographicalDesignationIrish);
            Assert.AreEqual("T\u0177'r Tuduriaid", tudor.HistoriographicalDesignationWelsh);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
            Assert.AreEqual("maison Tudor", tudor.HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("es-ES");
            Assert.AreEqual(tudor.HistoriographicalDesignationLatin, tudor.HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ga-IE");
            Assert.AreEqual("Julio-Claudian dynasty", RomanDynastyNames.JulioClaudian.GetDynasty().HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }
}
