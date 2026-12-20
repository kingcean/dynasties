using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class GermanTests
{
    [TestMethod]
    public void GermanPolitiesReserveZeroAndHaveDistinctValues()
    {
        Assert.IsFalse(Enum.IsDefined((GermanPolityNames)0));
        var values = Enum.GetValues<GermanPolityNames>();
        Assert.AreEqual(9, values.Length);
        Assert.AreEqual(values.Length, values.Distinct().Count());
        Assert.AreEqual(0x10, (int)GermanPolityNames.HolyRomanEmpire);
        Assert.AreEqual(0x20, (int)GermanPolityNames.ConfederationOfTheRhine);
        Assert.AreEqual(0x21, (int)GermanPolityNames.GermanConfederation);
        Assert.AreEqual(0x22, (int)GermanPolityNames.NorthGermanConfederation);
        Assert.AreEqual(0x30, (int)GermanPolityNames.GermanEmpire);
        Assert.AreEqual(0x31, (int)GermanPolityNames.WeimarRepublic);
        Assert.AreEqual(0x32, (int)GermanPolityNames.NaziGermany);
        Assert.AreEqual(0x40, (int)GermanPolityNames.FederalRepublicOfGermany);
        Assert.AreEqual(0x41, (int)GermanPolityNames.GermanDemocraticRepublic);
    }

    [TestMethod]
    public void GermanDynastiesPreserveValuesDatesAndPolities()
    {
        (GermanDynastyNames Name, int Value, int Start, int End, string English, GermanPolityNames[] Polities)[] cases =
        [
            (GermanDynastyNames.Ottonian, 0x101, 962, 1024, "Ottonian dynasty", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Salian, 0x102, 1024, 1125, "Salian dynasty", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Supplinburg, 0x103, 1125, 1137, "House of Supplinburg", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Hohenstaufen, 0x104, 1138, 1254, "Hohenstaufen dynasty", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Welf, 0x105, 1198, 1218, "House of Welf", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Habsburg, 0x106, 1273, 1740, "House of Habsburg", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Nassau, 0x107, 1292, 1298, "House of Nassau", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Luxembourg, 0x108, 1308, 1437, "House of Luxembourg", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Wittelsbach, 0x109, 1314, 1745, "House of Wittelsbach", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Lorraine, 0x10A, 1745, 1765, "House of Lorraine", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.HabsburgLorraine, 0x10B, 1765, 1806, "House of Habsburg-Lorraine", [GermanPolityNames.HolyRomanEmpire]),
            (GermanDynastyNames.Hohenzollern, 0x201, 1867, 1918, "House of Hohenzollern", [GermanPolityNames.NorthGermanConfederation, GermanPolityNames.GermanEmpire]),
        ];
        var values = Enum.GetValues<GermanDynastyNames>();
        Assert.IsFalse(Enum.IsDefined((GermanDynastyNames)0));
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
            EuropeanTestAssertions.AssertNames(info);
            var parallel = new GermanDynastyInfo[32];
            Parallel.For(0, parallel.Length, i => parallel[i] = name.GetDynasty());
            Assert.IsTrue(parallel.All(item => ReferenceEquals(info, item)), name.ToString());
        }
        Assert.ThrowsExactly<NotSupportedException>(() => ((GermanDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((GermanDynastyNames)0xFFFF).GetDynasty());
    }
}
