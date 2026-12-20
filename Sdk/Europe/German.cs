using System.Collections.Concurrent;

namespace Violty.Globalization;

/// <summary>
/// Identifies selected German historical polities and periods.
/// </summary>
/// <remarks>
/// Entries may describe overlapping states, confederations, or historical phases rather than distinct
/// sovereign states. The Holy Roman Empire included territories beyond modern Germany and had historical
/// connections to East Francia, but was not simply the same polity as a modern German state.
/// </remarks>
public enum GermanPolityNames : byte
{
    /// <summary>
    /// Holy Roman Empire (Sacrum Romanum Imperium / Heiliges Römisches Reich; conventionally 962–1806 CE); other starting dates are also used.
    /// </summary>
    HolyRomanEmpire = 0x10,

    /// <summary>
    /// Confederation of the Rhine (Rheinbund; 1806–1813 CE), a confederation of German states.
    /// </summary>
    ConfederationOfTheRhine = 0x20,

    /// <summary>
    /// German Confederation (Deutscher Bund; 1815–1866 CE), a confederation of states including Austria.
    /// </summary>
    GermanConfederation = 0x21,

    /// <summary>
    /// North German Confederation (Norddeutscher Bund; 1867–1871 CE), a federal state that developed into the German Empire.
    /// </summary>
    NorthGermanConfederation = 0x22,

    /// <summary>
    /// German Empire (Deutsches Kaiserreich; 1871–1918 CE), the imperial phase of the German Reich.
    /// </summary>
    GermanEmpire = 0x30,

    /// <summary>
    /// Weimar Republic (Weimarer Republik; 1919–1933 CE), the republican phase of the German Reich.
    /// </summary>
    WeimarRepublic = 0x31,

    /// <summary>
    /// Nazi Germany (Nationalsozialistisches Deutschland; 1933–1945 CE), the National Socialist phase of the German Reich.
    /// </summary>
    NaziGermany = 0x32,

    /// <summary>
    /// Federal Republic of Germany (Bundesrepublik Deutschland; 1949 CE–present), including reunified Germany since 1990.
    /// </summary>
    FederalRepublicOfGermany = 0x40,

    /// <summary>
    /// German Democratic Republic (Deutsche Demokratische Republik; 1949–1990 CE), commonly known as East Germany.
    /// </summary>
    GermanDemocraticRepublic = 0x41,
}

/// <summary>
/// Identifies selected ruling houses of the Holy Roman Empire and the German Empire.
/// </summary>
/// <remarks>Dates cover rule within the listed polities and may include interruptions or rival kings. Classifications can overlap through branches and marriage.</remarks>
public enum GermanDynastyNames
{
    /// <summary>
    /// Ottonian dynasty (Ottonen; 962–1024 CE in the Holy Roman Empire).
    /// </summary>
    Ottonian = 0x101,

    /// <summary>
    /// Salian dynasty (Salier; 1024–1125 CE).
    /// </summary>
    Salian = 0x102,

    /// <summary>
    /// House of Supplinburg (Süpplingenburger; 1125–1137 CE).
    /// </summary>
    Supplinburg = 0x103,

    /// <summary>
    /// Hohenstaufen dynasty (Staufer; 1138–1254 CE), with interruptions.
    /// </summary>
    Hohenstaufen = 0x104,

    /// <summary>
    /// House of Welf (Welfen; 1198–1218 CE), including contested rule.
    /// </summary>
    Welf = 0x105,

    /// <summary>
    /// House of Habsburg (Habsburger; 1273–1740 CE), with interruptions.
    /// </summary>
    Habsburg = 0x106,

    /// <summary>
    /// House of Nassau (Nassauer; 1292–1298 CE).
    /// </summary>
    Nassau = 0x107,

    /// <summary>
    /// House of Luxembourg (Luxemburger; 1308–1437 CE), with interruptions.
    /// </summary>
    Luxembourg = 0x108,

    /// <summary>
    /// House of Wittelsbach (Wittelsbacher; 1314–1745 CE), with interruptions.
    /// </summary>
    Wittelsbach = 0x109,

    /// <summary>
    /// House of Lorraine (Lothringen; 1745–1765 CE).
    /// </summary>
    Lorraine = 0x10A,

    /// <summary>
    /// House of Habsburg-Lorraine (Habsburg-Lothringen; 1765–1806 CE).
    /// </summary>
    HabsburgLorraine = 0x10B,

    /// <summary>
    /// House of Hohenzollern (Hohenzollern; 1867–1918 CE in the North German Confederation and German Empire).
    /// </summary>
    Hohenzollern = 0x201,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<GermanDynastyNames, GermanDynastyInfo> germanDynastyCache = new();

    /// <summary>
    /// Gets the historical information for a German dynasty.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Dates are inclusive year ranges and may include interruptions or rival rulers.</remarks>
    public static GermanDynastyInfo GetDynasty(this GermanDynastyNames name)
        => germanDynastyCache.GetOrAdd(name, CreateGermanDynasty);

    private static GermanDynastyInfo CreateGermanDynasty(GermanDynastyNames name)
        => name switch
        {
            GermanDynastyNames.Ottonian => new("Dynastia Ottoniana", "Δυναστεία των Οθωνιδών", "Ottonian dynasty", "dynastie ottonienne", "Dynastie der Ottonen", "dinastia ottoniana", "Оттоновская династия", "奥托王朝", 962, 1024, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Salian => new("Dynastia Salica", "Δυναστεία των Σαλίων", "Salian dynasty", "dynastie salienne", "Dynastie der Salier", "dinastia salica", "Салическая династия", "萨利安王朝", 1024, 1125, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Supplinburg => new("Domus Supplinburgensis", "Οίκος του Συπλίνμπουργκ", "House of Supplinburg", "maison de Supplinbourg", "Haus Süpplingenburg", "casato di Supplimburgo", "дом Супплинбургов", "苏普林堡家族", 1125, 1137, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Hohenstaufen => new("Dynastia Staufensis", "Δυναστεία των Χοενστάουφεν", "Hohenstaufen dynasty", "dynastie des Hohenstaufen", "Dynastie der Staufer", "dinastia degli Hohenstaufen", "династия Гогенштауфенов", "霍亨斯陶芬王朝", 1138, 1254, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Welf => new("Domus Welforum", "Οίκος των Γουέλφων", "House of Welf", "maison des Welf", "Haus Welf", "casato dei Welfen", "дом Вельфов", "韦尔夫家族", 1198, 1218, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Habsburg => new("Domus Habsburgensis", "Οίκος των Αψβούργων", "House of Habsburg", "maison de Habsbourg", "Haus Habsburg", "casato d'Asburgo", "дом Габсбургов", "哈布斯堡王朝", 1273, 1740, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Nassau => new("Domus Nassoviana", "Οίκος του Νασσάου", "House of Nassau", "maison de Nassau", "Haus Nassau", "casato di Nassau", "Нассауский дом", "拿骚家族", 1292, 1298, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Luxembourg => new("Domus Luxemburgensis", "Οίκος του Λουξεμβούργου", "House of Luxembourg", "maison de Luxembourg", "Haus Luxemburg", "casato di Lussemburgo", "Люксембургская династия", "卢森堡王朝", 1308, 1437, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Wittelsbach => new("Domus Wittelsbacensis", "Οίκος των Βίττελσμπαχ", "House of Wittelsbach", "maison de Wittelsbach", "Haus Wittelsbach", "casato di Wittelsbach", "дом Виттельсбахов", "维特尔斯巴赫家族", 1314, 1745, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Lorraine => new("Domus Lotharingiae", "Οίκος της Λωρραίνης", "House of Lorraine", "maison de Lorraine", "Haus Lothringen", "casato di Lorena", "Лотарингский дом", "洛林家族", 1745, 1765, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.HabsburgLorraine => new("Domus Habsburgo-Lotharingica", "Οίκος των Αψβούργων-Λωρραίνης", "House of Habsburg-Lorraine", "maison de Habsbourg-Lorraine", "Haus Habsburg-Lothringen", "casato d'Asburgo-Lorena", "Габсбургско-Лотарингский дом", "哈布斯堡-洛林王朝", 1765, 1806, [GermanPolityNames.HolyRomanEmpire]),
            GermanDynastyNames.Hohenzollern => new("Domus Hohenzollerana", "Οίκος των Χοεντσόλερν", "House of Hohenzollern", "maison de Hohenzollern", "Haus Hohenzollern", "casato degli Hohenzollern", "дом Гогенцоллернов", "霍亨索伦王朝", 1867, 1918, [GermanPolityNames.NorthGermanConfederation, GermanPolityNames.GermanEmpire]),
            _ => throw new NotSupportedException($"The German dynasty '{name}' is not supported."),
        };
}
