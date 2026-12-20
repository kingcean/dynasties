using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class FrenchTests
{
    [TestMethod]
    public void FrenchCatalogReturnsExpectedInformation()
    {
        (FrenchDynastyNames Name, int Value, int Start, int? End, string English, FrenchPolityNames[] Polities)[] cases =
        [
            (FrenchDynastyNames.Capetian, 0x101, 987, 1328, "Direct Capetian dynasty", [FrenchPolityNames.KingdomOfFrance]),
            (FrenchDynastyNames.Valois, 0x102, 1328, 1589, "House of Valois", [FrenchPolityNames.KingdomOfFrance]),
            (FrenchDynastyNames.Bourbon, 0x103, 1589, 1830, "House of Bourbon", [FrenchPolityNames.KingdomOfFrance]),
            (FrenchDynastyNames.Orleans, 0x104, 1830, 1848, "House of Orléans", [FrenchPolityNames.KingdomOfFrance]),
            (FrenchDynastyNames.Bonaparte, 0x201, 1804, 1870, "House of Bonaparte", [FrenchPolityNames.FirstFrenchEmpire, FrenchPolityNames.SecondFrenchEmpire]),
        ];
        var values = Enum.GetValues<FrenchDynastyNames>();
        Assert.IsFalse(Enum.IsDefined((FrenchDynastyNames)0));
        Assert.AreEqual(values.Length, values.Distinct().Count());
        CollectionAssert.AreEquivalent(values, cases.Select(x => x.Name).ToArray());
        foreach (var (name, value, start, end, english, polities) in cases)
        {
            var info = name.GetDynasty();
            Assert.AreEqual(value, (int)name);
            Assert.AreEqual(start, info.StartYear);
            Assert.AreEqual(end, info.EndYear);
            Assert.AreEqual(english, info.HistoriographicalDesignationEnglish);
            CollectionAssert.AreEqual(polities, info.Polities.ToArray());
            EuropeanTestAssertions.AssertNames(info);
            var parallel = new FrenchDynastyInfo[32];
            Parallel.For(0, parallel.Length, i => parallel[i] = name.GetDynasty());
            Assert.IsTrue(parallel.All(item => ReferenceEquals(info, item)));
        }
        Assert.ThrowsExactly<NotSupportedException>(() => ((FrenchDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((FrenchDynastyNames)0xFFFF).GetDynasty());
    }
}
