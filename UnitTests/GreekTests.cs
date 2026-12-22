namespace Violty.Globalization.Tests;

[TestClass]
public sealed class GreekTests
{
    [TestMethod]
    public void CityStatesHaveDistinctNonzeroValues()
    {
        var values = Enum.GetValues<AncientGreekCityStateNames>();
        Assert.IsFalse(Enum.IsDefined((AncientGreekCityStateNames)0));
        Assert.AreEqual(144, values.Length);
        Assert.AreEqual(values.Length, values.Distinct().Count());
        CollectionAssert.AreEqual(Enumerable.Range(1, 144).ToArray(), values.Select(value => (int)value).ToArray());
        AncientGreekCityStateNames[] original =
        [
            AncientGreekCityStateNames.Athens, AncientGreekCityStateNames.Sparta,
            AncientGreekCityStateNames.Corinth, AncientGreekCityStateNames.Thebes,
            AncientGreekCityStateNames.Argos, AncientGreekCityStateNames.Megara,
            AncientGreekCityStateNames.Aegina, AncientGreekCityStateNames.Chalcis,
            AncientGreekCityStateNames.Eretria, AncientGreekCityStateNames.Miletus,
            AncientGreekCityStateNames.Ephesus, AncientGreekCityStateNames.Byzantium,
            AncientGreekCityStateNames.Syracuse, AncientGreekCityStateNames.Taras,
            AncientGreekCityStateNames.Massalia, AncientGreekCityStateNames.Rhodes,
        ];
        for (var i = 0; i < original.Length; i++)
            Assert.AreEqual(i + 1, (int)original[i]);
        Assert.IsFalse(Enum.IsDefined(typeof(AncientGreekCityStateNames), "Zancle"));
        Assert.IsFalse(Enum.IsDefined(typeof(AncientGreekCityStateNames), "Velia"));
        Assert.AreEqual(0x1A, (int)AncientGreekCityStateNames.OrchomenusArcadia);
        Assert.AreEqual(0x27, (int)AncientGreekCityStateNames.OrchomenusBoeotia);
        Assert.AreEqual(0x46, (int)AncientGreekCityStateNames.NaxosCyclades);
        Assert.AreEqual(0x7B, (int)AncientGreekCityStateNames.NaxosSicily);
        Assert.AreEqual(0x6F, (int)AncientGreekCityStateNames.Sybaris);
        Assert.AreEqual(0x70, (int)AncientGreekCityStateNames.Thurii);
        Assert.AreEqual(0x80, (int)AncientGreekCityStateNames.Messana);
        Assert.AreEqual(0x88, (int)AncientGreekCityStateNames.SalamisCyprus);
        Assert.AreEqual(0x8B, (int)AncientGreekCityStateNames.Bura);
        Assert.AreEqual(0x90, (int)AncientGreekCityStateNames.MyrinaAeolis);
    }
}
