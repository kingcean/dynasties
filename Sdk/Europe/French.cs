using System.Collections.Concurrent;

namespace Violty.Globalization;

/// <summary>
/// Identifies selected French monarchical polities and phases.
/// </summary>
/// <remarks>These identifiers distinguish phases, not necessarily different states; early Frankish polities are represented by <see cref="GermaniPolityNames"/>.</remarks>
public enum FrenchPolityNames : byte
{
    /// <summary>
    /// Kingdom of France (Royaume de France; conventionally 987–1792 and 1814–1848 CE), with interruptions.
    /// </summary>
    KingdomOfFrance = 0x10,

    /// <summary>
    /// First French Empire (Empire français; 1804–1814 and 1815 CE).
    /// </summary>
    FirstFrenchEmpire = 0x20,

    /// <summary>
    /// Second French Empire (Empire français; 1852–1870 CE).
    /// </summary>
    SecondFrenchEmpire = 0x21,
}

/// <summary>
/// Identifies selected ruling houses of France.
/// </summary>
/// <remarks>Dates cover rule in the listed polities and may include interruptions. The direct Capetians, Valois, Bourbons and Orléans are related branches.</remarks>
public enum FrenchDynastyNames
{
    /// <summary>
    /// Direct Capetian dynasty (Capétiens directs; 987–1328 CE).
    /// </summary>
    Capetian = 0x101,

    /// <summary>
    /// House of Valois (maison de Valois; 1328–1589 CE), a Capetian branch.
    /// </summary>
    Valois = 0x102,

    /// <summary>
    /// House of Bourbon (maison de Bourbon; 1589–1830 CE), with interruptions and excluding the separately listed Orléans branch.
    /// </summary>
    Bourbon = 0x103,

    /// <summary>
    /// House of Orléans (maison d'Orléans; 1830–1848 CE), a Bourbon branch.
    /// </summary>
    Orleans = 0x104,

    /// <summary>
    /// House of Bonaparte (maison Bonaparte; 1804–1870 CE), with interruptions.
    /// </summary>
    Bonaparte = 0x201,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<FrenchDynastyNames, FrenchDynastyInfo> frenchDynastyCache = new();

    /// <summary>
    /// Gets the historical information for a French dynasty.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Dates are inclusive year ranges and may include interruptions.</remarks>
    public static FrenchDynastyInfo GetDynasty(this FrenchDynastyNames name)
        => frenchDynastyCache.GetOrAdd(name, CreateFrenchDynasty);

    private static FrenchDynastyInfo CreateFrenchDynasty(FrenchDynastyNames name)
        => name switch
        {
            FrenchDynastyNames.Capetian => new("Dynastia Capetiana directa", "Άμεσοι Καπετίδες", "Direct Capetian dynasty", "Capétiens directs", "direkte Kapetinger", "Capetingi diretti", "прямые Капетинги", "卡佩直系王朝", 987, 1328, [FrenchPolityNames.KingdomOfFrance]),
            FrenchDynastyNames.Valois => new("Domus Valesia", "Οίκος των Βαλουά", "House of Valois", "maison de Valois", "Haus Valois", "casato di Valois", "династия Валуа", "瓦卢瓦王朝", 1328, 1589, [FrenchPolityNames.KingdomOfFrance]),
            FrenchDynastyNames.Bourbon => new("Domus Borbonia", "Οίκος των Βουρβόνων", "House of Bourbon", "maison de Bourbon", "Haus Bourbon", "casato di Borbone", "династия Бурбонов", "波旁王朝", 1589, 1830, [FrenchPolityNames.KingdomOfFrance]),
            FrenchDynastyNames.Orleans => new("Domus Aurelianensis", "Οίκος της Ορλεάνης", "House of Orléans", "maison d'Orléans", "Haus Orléans", "casato d'Orléans", "Орлеанский дом", "奥尔良王朝", 1830, 1848, [FrenchPolityNames.KingdomOfFrance]),
            FrenchDynastyNames.Bonaparte => new("Domus Bonaparte", "Οίκος Βοναπάρτη", "House of Bonaparte", "maison Bonaparte", "Haus Bonaparte", "casato Bonaparte", "династия Бонапартов", "波拿巴王朝", 1804, 1870, [FrenchPolityNames.FirstFrenchEmpire, FrenchPolityNames.SecondFrenchEmpire]),
            _ => throw new NotSupportedException($"The French dynasty '{name}' is not supported."),
        };
}
