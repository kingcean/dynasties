using System.Collections.Concurrent;
using System.Globalization;

namespace Violty.Globalization;

/// <summary>
/// Identifies selected Nordic historical polities associated with ruling dynasties.
/// </summary>
/// <remarks>
/// Kingdoms could share a monarch without becoming one state. Finland was ruled as part of Sweden
/// before becoming an autonomous grand duchy under Russia; Iceland was a Danish possession before
/// becoming a separate kingdom in personal union with Denmark. This catalog is not exhaustive.
/// </remarks>
public enum NordicPolityNames : byte
{
    /// <summary>
    /// Kingdom of Denmark (Kongeriget Danmark; conventionally from the 10th century CE).
    /// </summary>
    Denmark = 0x10,

    /// <summary>
    /// Kingdom of Norway (Kongeriket Norge / Kongeriket Noreg; traditionally from c. 872 CE).
    /// </summary>
    Norway = 0x20,

    /// <summary>
    /// Kingdom of Sweden (Konungariket Sverige; conventionally from the late 10th century CE), including Finland while it was part of Sweden.
    /// </summary>
    Sweden = 0x30,

    /// <summary>
    /// Grand Duchy of Finland (Suomen suuriruhtinaskunta / Storfurstendömet Finland; 1809–1917 CE), under the Russian emperor.
    /// </summary>
    GrandDuchyOfFinland = 0x40,

    /// <summary>
    /// Kingdom of Iceland (Konungsríkið Ísland; 1918–1944 CE), in personal union with Denmark.
    /// </summary>
    KingdomOfIceland = 0x50,
}

/// <summary>
/// Identifies selected royal houses of the Nordic countries, from the Viking Age onwards.
/// </summary>
/// <remarks>
/// Dates give the overall recorded span of rule in the associated polities; they may include
/// interruptions, rival rulers and earlier or later dates for individual countries. Early royal
/// genealogies and dates are uncertain. Separately listed branches may be related, and not every
/// house is of Scandinavian origin. Denmark's Jelling house overlaps with the English House of
/// Denmark in <see cref="BritishDynastyNames"/>. Oldenburg, Holstein-Gottorp and Glücksburg are
/// treated as separate branches, and Swedish houses are not separate Finnish dynasties.
/// </remarks>
public enum NordicDynastyNames
{
    /// <summary>
    /// House of Jelling (Jellingdynastiet; c. 936–1042 CE), also known as the House of Knýtlinga.
    /// </summary>
    Jelling = 0x101,
    /// <summary>
    /// House of Estridsen (Estridsen; 1047–1412 CE), with interruptions; includes Margaret I's rule in Norway and Sweden.
    /// </summary>
    Estridsen = 0x102,
    /// <summary>
    /// Fairhair dynasty (Hårfagreætta; traditionally c. 872–970 CE in Norway), with uncertain early genealogy and dates.
    /// </summary>
    Fairhair = 0x201,
    /// <summary>
    /// House of Saint Olaf and Harald Hardrada (Hardrådeætta; 1015–1130 CE in Norway, with interruptions; 1042–1047 in Denmark).
    /// </summary>
    Hardrada = 0x202,
    /// <summary>
    /// House of Gille (Gilleætta; 1130–1217 CE in Norway), with interruptions and rival rulers; includes Inge II's maternal descent.
    /// </summary>
    Gille = 0x203,
    /// <summary>
    /// House of Sverre (Sverreætta; 1184–1319 CE in Norway); Sverre's claimed descent is disputed.
    /// </summary>
    Sverre = 0x204,
    /// <summary>
    /// House of Munsö (Munsöätten; traditionally c. 970–1060 CE in Sweden), with uncertain early dates and genealogy.
    /// </summary>
    Munso = 0x301,
    /// <summary>
    /// House of Stenkil (Stenkilska ätten; c. 1060–1125 CE in Sweden), with interruptions and disputed chronology.
    /// </summary>
    Stenkil = 0x302,
    /// <summary>
    /// House of Sverker (Sverkerska ätten; 1130–1222 CE in Sweden), with interruptions.
    /// </summary>
    Sverker = 0x303,
    /// <summary>
    /// House of Eric (Erikska ätten; c. 1156–1250 CE in Sweden), with interruptions.
    /// </summary>
    Eric = 0x304,
    /// <summary>
    /// House of Bjälbo (Bjälboätten; 1250–1387 CE across Sweden, Norway and Denmark).
    /// </summary>
    Bjalbo = 0x305,
    /// <summary>
    /// House of Mecklenburg (Mecklenburgska ätten; 1364–1389 CE in Sweden).
    /// </summary>
    Mecklenburg = 0x306,
    /// <summary>
    /// House of Griffin (Greifen; 1389–1442 CE across Norway, Denmark and Sweden), with interruptions.
    /// </summary>
    Griffin = 0x401,
    /// <summary>
    /// House of Wittelsbach, Palatinate-Neumarkt branch (Pfalz-Neumarkt; 1440–1448 CE across Denmark, Sweden and Norway).
    /// </summary>
    PalatinateNeumarkt = 0x402,
    /// <summary>
    /// House of Oldenburg (Oldenborg; 1448–1863 CE across Denmark, Norway and Sweden), excluding separately listed branches.
    /// </summary>
    Oldenburg = 0x403,
    /// <summary>
    /// House of Vasa (Vasaätten; 1523–1654 CE in Sweden).
    /// </summary>
    Vasa = 0x501,
    /// <summary>
    /// House of Palatinate-Zweibrücken (Pfalziska ätten; 1654–1720 CE in Sweden).
    /// </summary>
    PalatinateZweibrucken = 0x502,
    /// <summary>
    /// House of Hesse (Hessiska ätten; 1720–1751 CE in Sweden).
    /// </summary>
    Hesse = 0x503,
    /// <summary>
    /// House of Holstein-Gottorp (Holstein-Gottorpska ätten; 1751–1818 CE in Sweden and Norway).
    /// </summary>
    HolsteinGottorp = 0x504,
    /// <summary>
    /// House of Bernadotte (Bernadotteätten; 1818 CE–present in Sweden, and 1818–1905 in Norway).
    /// </summary>
    Bernadotte = 0x505,
    /// <summary>
    /// House of Glücksburg (Glücksborg; 1863 CE–present in Denmark, Norway from 1905, and Iceland in 1918–1944).
    /// </summary>
    Glucksburg = 0x506,
    /// <summary>
    /// House of Romanov (Романовы; 1809–1917 CE in the Grand Duchy of Finland).
    /// </summary>
    Romanov = 0x601,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<NordicDynastyNames, NordicDynastyInfo> nordicDynastyCache = new();

    /// <summary>
    /// Gets the historical information for a Nordic dynasty.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Year ranges are inclusive and may include interruptions or uncertain boundaries.</remarks>
    public static NordicDynastyInfo GetDynasty(this NordicDynastyNames name)
        => nordicDynastyCache.GetOrAdd(name, CreateNordicDynasty);

    private static NordicDynastyInfo CreateNordicDynasty(NordicDynastyNames name)
        => name switch
        {
            NordicDynastyNames.Jelling => new("Domus Iellingensis", "Οίκος του Γιέλινγκ", "House of Jelling", "maison de Jelling", "Haus Jelling", "casato di Jelling", "Йеллингская династия", "耶灵王朝", "Jellingdynastiet", "Jellingdynastiet", "Jellingdynastiet", "Jellingätten", "Jellingin suku", "Jellingættin", 936, 1042, [NordicPolityNames.Denmark, NordicPolityNames.Norway]),
            NordicDynastyNames.Estridsen => new("Domus Estridsen", "Οίκος των Εστρίντσεν", "House of Estridsen", "maison d'Estridsen", "Haus Estridsson", "casato di Estridsen", "династия Эстридсенов", "埃斯特里德森王朝", "Estridsen-slægten", "Estridsen-ætten", "Estridsen-ætta", "Estridska ätten", "Estridssonien suku", "Estridsen-ættin", 1047, 1412, [NordicPolityNames.Denmark, NordicPolityNames.Norway, NordicPolityNames.Sweden]),
            NordicDynastyNames.Fairhair => new("Dynastia Pulchricomata", "Δυναστεία του Ωραιοκόμη", "Fairhair dynasty", "dynastie de Harald à la Belle Chevelure", "Haus Schönhaar", "dinastia Bellachioma", "династия Прекрасноволосых", "美发王朝", "Hårfagreætten", "Hårfagreætten", "Hårfagreætta", "Hårfagreätten", "Kaunotukkien suku", "Hárfagraættin", 872, 970, [NordicPolityNames.Norway]),
            NordicDynastyNames.Hardrada => new("Domus Hardrada", "Οίκος του Χαράλντ Χαρντράντα", "House of Saint Olaf and Harald Hardrada", "maison de Saint-Olaf et Harald Hardrada", "Haus des heiligen Olaf und Harald Hardrada", "casato di sant'Olaf e Harald Hardrada", "династия Харальда Сурового", "哈拉尔三世王朝", "Hardrådeætten", "Hardrådeætten", "Hardrådeætta", "Hårdrådeätten", "Ankaran suku", "Harðráðaættin", 1015, 1130, [NordicPolityNames.Norway, NordicPolityNames.Denmark]),
            NordicDynastyNames.Gille => new("Domus Gille", "Οίκος του Γκίλε", "House of Gille", "maison de Gille", "Haus Gille", "casato di Gille", "династия Гилли", "吉勒王朝", "Gilleætten", "Gilleætten", "Gilleætta", "Gilleätten", "Gillen suku", "Gilleættin", 1130, 1217, [NordicPolityNames.Norway]),
            NordicDynastyNames.Sverre => new("Domus Sverrensis", "Οίκος του Σβέρε", "House of Sverre", "maison de Sverre", "Haus Sverre", "casato di Sverre", "династия Сверрира", "斯韦雷王朝", "Sverreætten", "Sverreætten", "Sverreætta", "Sverreätten", "Sverren suku", "Sverrisættin", 1184, 1319, [NordicPolityNames.Norway]),
            NordicDynastyNames.Munso => new("Domus Munsoviensis", "Οίκος του Μουνσό", "House of Munsö", "maison de Munsö", "Haus Munsö", "casato di Munsö", "династия Мунсё", "蒙瑟王朝", "Munsöslægten", "Munsöætten", "Munsöætta", "Munsöätten", "Munsön suku", "Munsöættin", 970, 1060, [NordicPolityNames.Sweden]),
            NordicDynastyNames.Stenkil => new("Domus Stenkiliana", "Οίκος του Στένκιλ", "House of Stenkil", "maison de Stenkil", "Haus Stenkil", "casato di Stenkil", "династия Стенкиля", "斯滕基尔王朝", "Stenkilslægten", "Stenkilætten", "Stenkilætta", "Stenkilska ätten", "Stenkilin suku", "Stenkilsættin", 1060, 1125, [NordicPolityNames.Sweden]),
            NordicDynastyNames.Sverker => new("Domus Sverkeriana", "Οίκος του Σβέρκερ", "House of Sverker", "maison de Sverker", "Haus Sverker", "casato di Sverker", "династия Сверкеров", "斯韦尔克王朝", "Sverkerslægten", "Sverkerætten", "Sverkerætta", "Sverkerska ätten", "Sverkerin suku", "Sverkerættin", 1130, 1222, [NordicPolityNames.Sweden]),
            NordicDynastyNames.Eric => new("Domus Ericiana", "Οίκος του Έρικ", "House of Eric", "maison d'Erik", "Haus Erik", "casato di Erik", "династия Эриков", "埃里克王朝", "Erikslægten", "Erikætten", "Erikætta", "Erikska ätten", "Eerikin suku", "Eiríksættin", 1156, 1250, [NordicPolityNames.Sweden]),
            NordicDynastyNames.Bjalbo => new("Domus Bialbensis", "Οίκος του Μπιέλμπο", "House of Bjälbo", "maison de Bjälbo", "Haus Bjälbo", "casato di Bjälbo", "династия Бьельбу", "比耶尔布王朝", "Bjælboætten", "Bjälboætten", "Bjälboætta", "Bjälboätten", "Bjälbon suku", "Bjälboættin", 1250, 1387, [NordicPolityNames.Sweden, NordicPolityNames.Norway, NordicPolityNames.Denmark]),
            NordicDynastyNames.Mecklenburg => new("Domus Megapolitana", "Οίκος του Μέκλενμπουργκ", "House of Mecklenburg", "maison de Mecklembourg", "Haus Mecklenburg", "casato di Meclemburgo", "Мекленбургский дом", "梅克伦堡王朝", "huset Mecklenburg", "huset Mecklenburg", "huset Mecklenburg", "Mecklenburgska ätten", "Mecklenburgin suku", "Mecklenburgarættin", 1364, 1389, [NordicPolityNames.Sweden]),
            NordicDynastyNames.Griffin => new("Domus Gryphorum", "Οίκος των Γρύφων", "House of Griffin", "maison de Poméranie", "Greifenhaus", "casato dei Grifoni", "династия Грифичей", "格里芬王朝", "huset Greifen", "huset Greifen", "huset Greifen", "Gripätten", "Greifenin suku", "Greifenættin", 1389, 1442, [NordicPolityNames.Norway, NordicPolityNames.Denmark, NordicPolityNames.Sweden]),
            NordicDynastyNames.PalatinateNeumarkt => new("Domus Palatina Neoforensis", "Οίκος του Παλατινάτου-Νόιμαρκτ", "House of Palatinate-Neumarkt", "maison de Palatinat-Neumarkt", "Haus Pfalz-Neumarkt", "casato del Palatinato-Neumarkt", "Пфальц-Ноймарктский дом", "普法尔茨-诺伊马克特王朝", "huset Pfalz-Neumarkt", "huset Pfalz-Neumarkt", "huset Pfalz-Neumarkt", "ätten Pfalz-Neumarkt", "Pfalz-Neumarktin suku", "Pfalz-Neumarkt-ættin", 1440, 1448, [NordicPolityNames.Denmark, NordicPolityNames.Sweden, NordicPolityNames.Norway]),
            NordicDynastyNames.Oldenburg => new("Domus Oldenburgensis", "Οίκος του Όλντενμπουργκ", "House of Oldenburg", "maison d'Oldenbourg", "Haus Oldenburg", "casato di Oldenburg", "Ольденбургская династия", "奥尔登堡王朝", "huset Oldenborg", "huset Oldenburg", "huset Oldenburg", "Oldenburgska ätten", "Oldenburgin suku", "Oldinborgarættin", 1448, 1863, [NordicPolityNames.Denmark, NordicPolityNames.Norway, NordicPolityNames.Sweden]),
            NordicDynastyNames.Vasa => new("Domus Vasa", "Οίκος των Βάσα", "House of Vasa", "maison Vasa", "Haus Wasa", "casato dei Vasa", "династия Ваза", "瓦萨王朝", "Vasaslægten", "Vasaætten", "Vasaætta", "Vasaätten", "Vaasa-suku", "Vasaættin", 1523, 1654, [NordicPolityNames.Sweden]),
            NordicDynastyNames.PalatinateZweibrucken => new("Domus Palatina Bipontina", "Οίκος του Παλατινάτου-Τσβάιμπρυκεν", "House of Palatinate-Zweibrücken", "maison de Palatinat-Deux-Ponts", "Haus Pfalz-Zweibrücken", "casato del Palatinato-Zweibrücken", "Пфальц-Цвейбрюккенская династия", "普法尔茨-茨魏布吕肯王朝", "huset Pfalz-Zweibrücken", "huset Pfalz-Zweibrücken", "huset Pfalz-Zweibrücken", "Pfalziska ätten", "Pfalzin suku", "Pfalz-Zweibrücken-ættin", 1654, 1720, [NordicPolityNames.Sweden]),
            NordicDynastyNames.Hesse => new("Domus Hassiae", "Οίκος της Έσσης", "House of Hesse", "maison de Hesse", "Haus Hessen", "casato d'Assia", "Гессенский дом", "黑森王朝", "huset Hessen", "huset Hessen", "huset Hessen", "Hessiska ätten", "Hessenin suku", "Hessenættin", 1720, 1751, [NordicPolityNames.Sweden]),
            NordicDynastyNames.HolsteinGottorp => new("Domus Holsatiae Gottorpensis", "Οίκος του Χολστάιν-Γκότορπ", "House of Holstein-Gottorp", "maison de Holstein-Gottorp", "Haus Holstein-Gottorp", "casato di Holstein-Gottorp", "Гольштейн-Готторпская династия", "荷尔斯泰因-戈托普王朝", "huset Holsten-Gottorp", "huset Holstein-Gottorp", "huset Holstein-Gottorp", "Holstein-Gottorpska ätten", "Holstein-Gottorpin suku", "Holstein-Gottorp-ættin", 1751, 1818, [NordicPolityNames.Sweden, NordicPolityNames.Norway]),
            NordicDynastyNames.Bernadotte => new("Domus Bernadotte", "Οίκος των Μπερναντότ", "House of Bernadotte", "maison Bernadotte", "Haus Bernadotte", "casato dei Bernadotte", "династия Бернадотов", "贝尔纳多特王朝", "huset Bernadotte", "huset Bernadotte", "huset Bernadotte", "Bernadotteätten", "Bernadotten suku", "Bernadotteættin", 1818, null, [NordicPolityNames.Sweden, NordicPolityNames.Norway]),
            NordicDynastyNames.Glucksburg => new("Domus Glücksburgensis", "Οίκος του Γκλύξμπουργκ", "House of Glücksburg", "maison de Glücksbourg", "Haus Glücksburg", "casato di Glücksburg", "династия Глюксбургов", "格吕克斯堡王朝", "huset Glücksborg", "huset Glücksburg", "huset Glücksburg", "huset Glücksburg", "Glücksburgin suku", "Glücksborgarættin", 1863, null, [NordicPolityNames.Denmark, NordicPolityNames.Norway, NordicPolityNames.KingdomOfIceland]),
            NordicDynastyNames.Romanov => new("Domus Romanov", "Οίκος των Ρομανόφ", "House of Romanov", "maison Romanov", "Haus Romanow", "casato dei Romanov", "династия Романовых", "罗曼诺夫王朝", "huset Romanov", "huset Romanov", "huset Romanov", "ätten Romanov", "Romanovien suku", "Romanovættin", 1809, 1917, [NordicPolityNames.GrandDuchyOfFinland]),
            _ => throw new NotSupportedException($"The Nordic dynasty '{name}' is not supported."),
        };
}
