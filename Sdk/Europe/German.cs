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
/// Identifies states of the German Confederation (1815–1866), the North German Confederation
/// (1867–1871), and the German Empire (1871–1918).
/// </summary>
/// <remarks>
/// This catalog includes states that ceased to exist or were reorganized during these periods,
/// not a comprehensive list of territories of the Holy Roman Empire. Dates describe the
/// historical polities, not necessarily their membership of any particular federation. Some
/// entries overlap because a state was reorganized. Membership and boundaries changed;
/// the entries do not imply that every state belonged to every federation or existed concurrently.
/// Austria, Prussia, and other monarchies included territories outside the German Confederation.
/// Numeric values are identifiers, not an encoding of political subordination.
/// </remarks>
public enum NineteenthCenturyGermanFederalStateNames : byte
{
    /// <summary>
    /// Kingdom of Prussia (Königreich Preußen; 1701–1918).
    /// </summary>
    Prussia = 0x01,
    /// <summary>
    /// Kingdom of Bavaria (Königreich Bayern; 1806–1918).
    /// </summary>
    Bavaria = 0x02,
    /// <summary>
    /// Kingdom of Saxony (Königreich Sachsen; 1806–1918).
    /// </summary>
    Saxony = 0x03,
    /// <summary>
    /// Kingdom of Württemberg (Königreich Württemberg; 1806–1918).
    /// </summary>
    Wurttemberg = 0x04,
    /// <summary>
    /// Kingdom of Hanover (Königreich Hannover; 1814–1866), annexed by Prussia.
    /// </summary>
    Hanover = 0x05,

    /// <summary>
    /// Grand Duchy of Baden (Großherzogtum Baden; 1806–1918).
    /// </summary>
    Baden = 0x11,
    /// <summary>
    /// Grand Duchy of Hesse, or Hesse-Darmstadt (Großherzogtum Hessen; 1806–1918).
    /// </summary>
    HesseDarmstadt = 0x12,
    /// <summary>
    /// Grand Duchy of Mecklenburg-Schwerin (Großherzogtum Mecklenburg-Schwerin; 1815–1918).
    /// </summary>
    MecklenburgSchwerin = 0x13,
    /// <summary>
    /// Grand Duchy of Mecklenburg-Strelitz (Großherzogtum Mecklenburg-Strelitz; 1815–1918).
    /// </summary>
    MecklenburgStrelitz = 0x14,
    /// <summary>
    /// Grand Duchy of Oldenburg (Großherzogtum Oldenburg; 1815–1918).
    /// </summary>
    Oldenburg = 0x15,
    /// <summary>
    /// Grand Duchy of Saxe-Weimar-Eisenach (Großherzogtum Sachsen-Weimar-Eisenach; 1815–1918).
    /// </summary>
    SaxeWeimarEisenach = 0x16,
    /// <summary>
    /// Grand Duchy of Luxembourg (Großherzogtum Luxemburg; 1815–present), a German Confederation member until 1866.
    /// </summary>
    Luxembourg = 0x17,

    /// <summary>
    /// Austrian Empire (Kaisertum Österreich; 1804–1867), a German Confederation member until 1866.
    /// </summary>
    Austria = 0x20,

    /// <summary>
    /// Duchy of Anhalt (Herzogtum Anhalt; 1863–1918), formed by dynastic inheritance under Anhalt-Dessau.
    /// </summary>
    Anhalt = 0x21,
    /// <summary>
    /// Duchy of Brunswick (Herzogtum Braunschweig; 1814–1918).
    /// </summary>
    Brunswick = 0x22,
    /// <summary>
    /// Duchy of Saxe-Altenburg (Herzogtum Sachsen-Altenburg; 1826–1918).
    /// </summary>
    SaxeAltenburg = 0x23,
    /// <summary>
    /// Duchy of Saxe-Coburg and Gotha (Herzogtum Sachsen-Coburg und Gotha; 1826–1918).
    /// </summary>
    SaxeCoburgGotha = 0x24,
    /// <summary>
    /// Duchy of Saxe-Meiningen (Herzogtum Sachsen-Meiningen; 1680–1918).
    /// </summary>
    SaxeMeiningen = 0x25,
    /// <summary>
    /// Duchy of Holstein (Herzogtum Holstein; until 1866), ruled by the Danish crown until 1864 and annexed by Prussia in 1866.
    /// </summary>
    Holstein = 0x26,
    /// <summary>
    /// Duchy of Saxe-Lauenburg (Herzogtum Sachsen-Lauenburg; until 1876).
    /// </summary>
    /// <remarks>Its separate Confederation membership was represented together with Holstein; it was incorporated into Prussia in 1876.</remarks>
    SaxeLauenburg = 0x27,
    /// <summary>
    /// Duchy of Limburg (Herzogtum Limburg; 1839–1866 in the German Confederation).
    /// </summary>
    /// <remarks>The federal territory comprised most of the Dutch province, excluding Maastricht and Venlo.</remarks>
    Limburg = 0x28,
    /// <summary>
    /// Duchy of Nassau (Herzogtum Nassau; 1806–1866), annexed by Prussia.
    /// </summary>
    /// <remarks>
    /// Formed in 1806 under the joint rule of the Nassau-Usingen and Nassau-Weilburg lines;
    /// from 1816 it was ruled by Nassau-Weilburg alone. The 1815 federal act named both lines;
    /// accounts differ on whether their territories should be counted as separate members.
    /// </remarks>
    Nassau = 0x29,
    /// <summary>
    /// Duchy of Anhalt-Dessau (Herzogtum Anhalt-Dessau; 1807–1863), succeeded by the united Duchy of Anhalt.
    /// </summary>
    AnhaltDessau = 0x2C,
    /// <summary>
    /// Duchy of Anhalt-Bernburg (Herzogtum Anhalt-Bernburg; 1807–1863).
    /// </summary>
    AnhaltBernburg = 0x2D,
    /// <summary>
    /// Duchy of Anhalt-Köthen (Herzogtum Anhalt-Köthen; 1807–1847).
    /// </summary>
    AnhaltKothen = 0x2E,
    /// <summary>
    /// Duchy of Saxe-Gotha-Altenburg (Herzogtum Sachsen-Gotha-Altenburg; 1672–1826).
    /// </summary>
    SaxeGothaAltenburg = 0x2F,
    /// <summary>
    /// Duchy of Saxe-Coburg-Saalfeld (Herzogtum Sachsen-Coburg-Saalfeld; 1735–1826).
    /// </summary>
    SaxeCoburgSaalfeld = 0x30,
    /// <summary>
    /// Duchy of Saxe-Hildburghausen (Herzogtum Sachsen-Hildburghausen; 1680–1826).
    /// </summary>
    /// <remarks>The 1826 territorial redistribution established Saxe-Altenburg; it was not merely a change of name.</remarks>
    SaxeHildburghausen = 0x31,

    /// <summary>
    /// Principality of Waldeck and Pyrmont (Fürstentum Waldeck und Pyrmont; until 1918).
    /// </summary>
    WaldeckPyrmont = 0x41,
    /// <summary>
    /// Principality of Lippe (Fürstentum Lippe; 1789–1918).
    /// </summary>
    Lippe = 0x42,
    /// <summary>
    /// Principality of Schaumburg-Lippe (Fürstentum Schaumburg-Lippe; 1807–1918).
    /// </summary>
    SchaumburgLippe = 0x43,
    /// <summary>
    /// Principality of Schwarzburg-Rudolstadt (Fürstentum Schwarzburg-Rudolstadt; 1710–1918).
    /// </summary>
    SchwarzburgRudolstadt = 0x44,
    /// <summary>
    /// Principality of Schwarzburg-Sondershausen (Fürstentum Schwarzburg-Sondershausen; 1697–1918).
    /// </summary>
    SchwarzburgSondershausen = 0x45,
    /// <summary>
    /// Principality of Reuss Elder Line (Fürstentum Reuß ältere Linie; 1778–1918).
    /// </summary>
    ReussElderLine = 0x46,
    /// <summary>
    /// Principality of Reuss Younger Line (Fürstentum Reuß jüngere Linie; 1848–1918).
    /// </summary>
    /// <remarks>Previously Reuss-Schleiz, it absorbed Reuss-Ebersdorf and adopted the younger-line name in 1848.</remarks>
    ReussYoungerLine = 0x47,
    /// <summary>
    /// Principality of Liechtenstein (Fürstentum Liechtenstein; 1719–present), a German Confederation member until 1866.
    /// </summary>
    Liechtenstein = 0x48,
    /// <summary>
    /// Principality of Hohenzollern-Hechingen (Fürstentum Hohenzollern-Hechingen; 1623–1850), ceded to Prussia.
    /// </summary>
    HohenzollernHechingen = 0x49,
    /// <summary>
    /// Principality of Hohenzollern-Sigmaringen (Fürstentum Hohenzollern-Sigmaringen; 1623–1850), ceded to Prussia.
    /// </summary>
    HohenzollernSigmaringen = 0x4A,
    /// <summary>
    /// Principality of Reuss-Lobenstein (Fürstentum Reuß-Lobenstein; 1678–1824).
    /// </summary>
    ReussLobenstein = 0x4B,
    /// <summary>
    /// Principality of Reuss-Ebersdorf (Fürstentum Reuß-Ebersdorf; 1678–1848), including Reuss-Lobenstein-Ebersdorf from 1824.
    /// </summary>
    ReussEbersdorf = 0x4C,

    /// <summary>
    /// Electorate of Hesse, or Hesse-Kassel (Kurfürstentum Hessen; 1803–1866), annexed by Prussia.
    /// </summary>
    HesseKassel = 0x51,
    /// <summary>
    /// Landgraviate of Hesse-Homburg (Landgrafschaft Hessen-Homburg; until 1866), a Confederation member from 1817.
    /// </summary>
    HesseHomburg = 0x52,

    /// <summary>
    /// Free Hanseatic City of Bremen (Freie Hansestadt Bremen; Confederation and Empire member, 1815–1918).
    /// </summary>
    Bremen = 0x61,
    /// <summary>
    /// Free and Hanseatic City of Hamburg (Freie und Hansestadt Hamburg; Confederation and Empire member, 1815–1918).
    /// </summary>
    Hamburg = 0x62,
    /// <summary>
    /// Free and Hanseatic City of Lübeck (Freie und Hansestadt Lübeck; Confederation and Empire member, 1815–1918).
    /// </summary>
    Lubeck = 0x63,
    /// <summary>
    /// Free City of Frankfurt (Freie Stadt Frankfurt; 1815–1866), annexed by Prussia.
    /// </summary>
    Frankfurt = 0x64,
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
        => germanDynastyCache.GetOrAdd(name, CreateDynasty);

    private static GermanDynastyInfo CreateDynasty(GermanDynastyNames name)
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
