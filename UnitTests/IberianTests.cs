using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class IberianTests
{
    [TestMethod]
    public void IberianCatalogReturnsExpectedInformation()
    {
        (IberianDynastyNames Name, int Value, int Start, int? End, string English, IberianPolityNames[] Polities)[] cases =
        [
            (IberianDynastyNames.AsturLeonese, 0x101, 739, 1037, "Astur-Leonese dynasty", [IberianPolityNames.Asturias, IberianPolityNames.Leon]),
            (IberianDynastyNames.Jimenez, 0x102, 905, 1234, "Jiménez dynasty", [IberianPolityNames.Navarre, IberianPolityNames.Aragon, IberianPolityNames.Castile, IberianPolityNames.Leon]),
            (IberianDynastyNames.Barcelona, 0x103, 1137, 1410, "House of Barcelona", [IberianPolityNames.Aragon]),
            (IberianDynastyNames.BurgundyIvrea, 0x104, 1126, 1369, "House of Burgundy-Ivrea", [IberianPolityNames.Castile, IberianPolityNames.Leon]),
            (IberianDynastyNames.Trastamara, 0x105, 1369, 1555, "House of Trastámara", [IberianPolityNames.Castile, IberianPolityNames.Aragon, IberianPolityNames.Spain]),
            (IberianDynastyNames.PortugueseBurgundy, 0x201, 1139, 1383, "Portuguese House of Burgundy", [IberianPolityNames.Portugal]),
            (IberianDynastyNames.Aviz, 0x202, 1385, 1580, "House of Aviz", [IberianPolityNames.Portugal]),
            (IberianDynastyNames.Braganza, 0x203, 1640, 1910, "House of Braganza", [IberianPolityNames.Portugal]),
            (IberianDynastyNames.Habsburg, 0x301, 1516, 1700, "Spanish Habsburgs", [IberianPolityNames.Spain, IberianPolityNames.Portugal]),
            (IberianDynastyNames.Bourbon, 0x302, 1700, null, "Spanish House of Bourbon", [IberianPolityNames.Spain]),
            (IberianDynastyNames.Bonaparte, 0x303, 1808, 1813, "House of Bonaparte in Spain", [IberianPolityNames.Spain]),
            (IberianDynastyNames.Savoy, 0x304, 1870, 1873, "House of Savoy in Spain", [IberianPolityNames.Spain]),
            (IberianDynastyNames.Umayyad, 0x401, 756, 1031, "Umayyads of Córdoba", [IberianPolityNames.EmirateOfCordoba, IberianPolityNames.CaliphateOfCordoba]),
            (IberianDynastyNames.Almoravid, 0x402, 1090, 1147, "Almoravid dynasty", [IberianPolityNames.AlmoravidAlAndalus]),
            (IberianDynastyNames.Almohad, 0x403, 1146, 1248, "Almohad dynasty", [IberianPolityNames.AlmohadAlAndalus]),
            (IberianDynastyNames.Nasrid, 0x404, 1238, 1492, "Nasrid dynasty", [IberianPolityNames.EmirateOfGranada]),
        ];
        var values = Enum.GetValues<IberianDynastyNames>();
        Assert.IsFalse(Enum.IsDefined((IberianDynastyNames)0));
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
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationSpanish), name.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationPortuguese), name.ToString());
            EuropeanTestAssertions.AssertNames(info);
            var parallel = new IberianDynastyInfo[32];
            Parallel.For(0, parallel.Length, i => parallel[i] = name.GetDynasty());
            Assert.IsTrue(parallel.All(item => ReferenceEquals(info, item)));
        }
        Assert.ThrowsExactly<NotSupportedException>(() => ((IberianDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((IberianDynastyNames)0xFFFF).GetDynasty());
    }

    [TestMethod]
    public void IberianNamesSelectSpanishAndPortugueseWithoutChangingOtherLanguages()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            foreach (var name in Enum.GetValues<IberianDynastyNames>())
            {
                BaseEuropeDynastyInfo info = name.GetDynasty();
                var iberian = name.GetDynasty();
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("es-MX");
                Assert.AreEqual(iberian.HistoriographicalDesignationSpanish, info.HistoriographicalDesignation, name.ToString());
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("pt-BR");
                Assert.AreEqual(iberian.HistoriographicalDesignationPortuguese, info.HistoriographicalDesignation, name.ToString());
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-GB");
                Assert.AreEqual(iberian.HistoriographicalDesignationEnglish, info.HistoriographicalDesignation, name.ToString());
            }
            var braganza = IberianDynastyNames.Braganza.GetDynasty();
            Assert.AreEqual("casa de Braganza", braganza.HistoriographicalDesignationSpanish);
            Assert.AreEqual("casa de Bragança", braganza.HistoriographicalDesignationPortuguese);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
            Assert.AreEqual("maison de Bragance", braganza.HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("es-ES");
            Assert.AreEqual("Dynastia Iulio-Claudia", RomanDynastyNames.JulioClaudian.GetDynasty().HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }
}
