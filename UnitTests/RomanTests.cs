using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class RomanTests
{
    [TestMethod]
    public void PolityNamesReserveZeroAndDistinguishRelatedStates()
    {
        Assert.IsFalse(Enum.IsDefined((RomanPolityNames)0));
        Assert.AreEqual(0x10, (int)RomanPolityNames.RomanKingdom);
        Assert.AreEqual(0x20, (int)RomanPolityNames.RomanRepublic);
        Assert.AreEqual(0x30, (int)RomanPolityNames.RomanEmpire);
        Assert.AreEqual(0x31, (int)RomanPolityNames.WesternRomanEmpire);
        Assert.AreEqual(0x32, (int)RomanPolityNames.ByzantineEmpire);
        Assert.AreEqual(0x33, (int)RomanPolityNames.EmpireOfNicaea);
        Assert.AreEqual(0x34, (int)RomanPolityNames.LatinEmpire);
        var values = Enum.GetValues<RomanPolityNames>();
        Assert.AreEqual(values.Length, values.Distinct().Count());
        Assert.IsFalse(Enum.IsDefined(typeof(RomanPolityNames), "EasternRomanEmpire"));
    }

    [TestMethod]
    public void DynastyNamesReserveZeroAndUseDistinctRanges()
    {
        Assert.IsFalse(Enum.IsDefined((RomanDynastyNames)0));
        var values = Enum.GetValues<RomanDynastyNames>();
        Assert.AreEqual(values.Length, values.Distinct().Count());
        Assert.AreEqual(0x101, (int)RomanDynastyNames.JulioClaudian);
        Assert.AreEqual(0x108, (int)RomanDynastyNames.Theodosian);
        Assert.AreEqual(0x201, (int)RomanDynastyNames.Leonid);
        Assert.AreEqual(0x20B, (int)RomanDynastyNames.Laskaris);
        Assert.AreEqual(0x20C, (int)RomanDynastyNames.Palaiologos);
        Assert.IsTrue(values.All(value => (int)value is >= 0x101 and <= 0x108 or >= 0x201 and <= 0x20C));
    }
}
