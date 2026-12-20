using System.Collections.Concurrent;

namespace Violty.Globalization;

/// <summary>
/// Identifies selected historical polities of the Iberian Peninsula.
/// </summary>
/// <remarks>Some polities coexisted, overlapped, or shared a ruler; these identifiers do not imply a single Iberian state or uninterrupted independence.</remarks>
public enum IberianPolityNames : byte
{
    /// <summary>
    /// Kingdom of Asturias (Reino de Asturias; traditionally c. 718–910 CE).
    /// </summary>
    Asturias = 0x10,
    /// <summary>
    /// Kingdom of León (Reino de León; from 910 CE), permanently united with Castile from 1230.
    /// </summary>
    Leon = 0x11,
    /// <summary>
    /// Kingdom of Castile (Reino de Castilla; from 1035 CE), including the Crown of Castile.
    /// </summary>
    Castile = 0x12,
    /// <summary>
    /// Kingdom of Navarre (Reino de Navarra; from the 9th century CE), including Pamplona and its later northern and southern parts.
    /// </summary>
    Navarre = 0x13,
    /// <summary>
    /// Kingdom and Crown of Aragon (Reino de Aragón / Corona d'Aragó; 1035–1716 CE).
    /// </summary>
    Aragon = 0x14,
    /// <summary>
    /// Kingdom of Portugal (Reino de Portugal; 1139–1910 CE), with recognition dates varying by source.
    /// </summary>
    Portugal = 0x20,
    /// <summary>
    /// Spanish monarchy (Monarquía de España; conventionally from 1516 CE), with republican and other interruptions.
    /// </summary>
    Spain = 0x30,
    /// <summary>
    /// Emirate of Córdoba (إمارة قرطبة; 756–929 CE).
    /// </summary>
    EmirateOfCordoba = 0x40,
    /// <summary>
    /// Caliphate of Córdoba (خلافة قرطبة; 929–1031 CE).
    /// </summary>
    CaliphateOfCordoba = 0x41,
    /// <summary>
    /// Almoravid rule in al-Andalus (المرابطون; c. 1090–1147 CE).
    /// </summary>
    AlmoravidAlAndalus = 0x42,
    /// <summary>
    /// Almohad rule in al-Andalus (الموحدون; c. 1146–1248 CE for its principal territories).
    /// </summary>
    AlmohadAlAndalus = 0x43,
    /// <summary>
    /// Nasrid Emirate of Granada (إمارة غرناطة; 1238–1492 CE in Granada).
    /// </summary>
    EmirateOfGranada = 0x44,
}

/// <summary>
/// Identifies selected ruling houses in the Iberian Peninsula.
/// </summary>
/// <remarks>Dates cover rule in the associated polities, not a family's entire history. Spans may include interruptions and overlapping branches; the catalog is not exhaustive.</remarks>
public enum IberianDynastyNames
{
    /// <summary>
    /// Astur-Leonese dynasty (dinastía asturleonesa; c. 739–1037 CE).
    /// </summary>
    AsturLeonese = 0x101,
    /// <summary>
    /// Jiménez dynasty (dinastía Jimena; 905–1234 CE), in Navarre and other kingdoms.
    /// </summary>
    Jimenez = 0x102,
    /// <summary>
    /// House of Barcelona (casa de Barcelona; 1137–1410 CE), ruling Aragon first through a prince and then kings.
    /// </summary>
    Barcelona = 0x103,
    /// <summary>
    /// House of Burgundy-Ivrea (casa de Borgoña; 1126–1369 CE in Castile and León), including related branches.
    /// </summary>
    BurgundyIvrea = 0x104,
    /// <summary>
    /// House of Trastámara (casa de Trastámara; 1369–1555 CE), in Castile and Aragon.
    /// </summary>
    Trastamara = 0x105,
    /// <summary>
    /// Portuguese House of Burgundy (casa de Borgonha; 1139–1383 CE).
    /// </summary>
    PortugueseBurgundy = 0x201,
    /// <summary>
    /// House of Aviz (casa de Avis; 1385–1580 CE).
    /// </summary>
    Aviz = 0x202,
    /// <summary>
    /// House of Braganza (casa de Bragança; 1640–1910 CE in Portugal), including its later branch.
    /// </summary>
    Braganza = 0x203,
    /// <summary>
    /// Spanish Habsburgs (casa de Austria; 1516–1700 CE in Spain and 1580–1640 CE in Portugal).
    /// </summary>
    Habsburg = 0x301,
    /// <summary>
    /// Spanish House of Bourbon (casa de Borbón; 1700 CE–present), with interruptions.
    /// </summary>
    Bourbon = 0x302,
    /// <summary>
    /// House of Bonaparte (casa de Bonaparte; 1808–1813 CE in Spain).
    /// </summary>
    Bonaparte = 0x303,
    /// <summary>
    /// House of Savoy (casa de Saboya; 1870–1873 CE in Spain).
    /// </summary>
    Savoy = 0x304,
    /// <summary>
    /// Umayyads of Córdoba (بنو أمية; 756–1031 CE), with interruptions during the caliphate's final years.
    /// </summary>
    Umayyad = 0x401,
    /// <summary>
    /// Almoravid dynasty (المرابطون; c. 1090–1147 CE in al-Andalus).
    /// </summary>
    Almoravid = 0x402,
    /// <summary>
    /// Almohad dynasty (الموحدون; c. 1146–1248 CE in the principal territories of al-Andalus).
    /// </summary>
    Almohad = 0x403,
    /// <summary>
    /// Nasrid dynasty (بنو نصر; 1238–1492 CE in Granada).
    /// </summary>
    Nasrid = 0x404,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<IberianDynastyNames, IberianDynastyInfo> iberianDynastyCache = new();

    /// <summary>
    /// Gets the historical information for an Iberian dynasty.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Dates are inclusive year ranges and may include interruptions or approximate boundaries.</remarks>
    public static IberianDynastyInfo GetDynasty(this IberianDynastyNames name)
        => iberianDynastyCache.GetOrAdd(name, CreateIberianDynasty);

    private static IberianDynastyInfo CreateIberianDynasty(IberianDynastyNames name)
        => name switch
        {
            IberianDynastyNames.AsturLeonese => new("Dynastia Asturica Legionensis", "Αστουριανολεονική δυναστεία", "Astur-Leonese dynasty", "dynastie asturo-léonaise", "asturisch-leonesische Dynastie", "dinastia astur-leonese", "Астурийско-леонская династия", "阿斯图里亚斯-莱昂王朝", "dinastía asturleonesa", "dinastia asturo-leonesa", 739, 1037, [IberianPolityNames.Asturias, IberianPolityNames.Leon]),
            IberianDynastyNames.Jimenez => new("Dynastia Ximenia", "Δυναστεία των Χιμένεθ", "Jiménez dynasty", "dynastie Jiménez", "Jiménez-Dynastie", "dinastia Jiménez", "династия Хименес", "希梅尼斯王朝", "dinastía Jimena", "dinastia Jimena", 905, 1234, [IberianPolityNames.Navarre, IberianPolityNames.Aragon, IberianPolityNames.Castile, IberianPolityNames.Leon]),
            IberianDynastyNames.Barcelona => new("Domus Barcinonensis", "Οίκος της Βαρκελώνης", "House of Barcelona", "maison de Barcelone", "Haus Barcelona", "casato di Barcellona", "Барселонский дом", "巴塞罗那王朝", "casa de Barcelona", "casa de Barcelona", 1137, 1410, [IberianPolityNames.Aragon]),
            IberianDynastyNames.BurgundyIvrea => new("Domus Burgundiae et Eporediae", "Οίκος της Βουργουνδίας-Ιβρέας", "House of Burgundy-Ivrea", "maison de Bourgogne-Ivrée", "Haus Burgund-Ivrea", "casato di Borgogna-Ivrea", "Бургундско-Иврейская династия", "勃艮第-伊夫雷亚王朝", "casa de Borgoña-Ivrea", "casa de Borgonha-Ivreia", 1126, 1369, [IberianPolityNames.Castile, IberianPolityNames.Leon]),
            IberianDynastyNames.Trastamara => new("Domus Trastamara", "Οίκος της Τραστάμαρα", "House of Trastámara", "maison de Trastamare", "Haus Trastámara", "casato di Trastámara", "династия Трастамара", "特拉斯塔马拉王朝", "casa de Trastámara", "casa de Trastâmara", 1369, 1555, [IberianPolityNames.Castile, IberianPolityNames.Aragon, IberianPolityNames.Spain]),
            IberianDynastyNames.PortugueseBurgundy => new("Domus Burgundiae Lusitana", "Οίκος της Βουργουνδίας της Πορτογαλίας", "Portuguese House of Burgundy", "maison de Bourgogne du Portugal", "portugiesisches Haus Burgund", "casato portoghese di Borgogna", "Португальский Бургундский дом", "葡萄牙勃艮第王朝", "casa de Borgoña de Portugal", "casa de Borgonha de Portugal", 1139, 1383, [IberianPolityNames.Portugal]),
            IberianDynastyNames.Aviz => new("Domus Avisiensis", "Οίκος των Αβίζ", "House of Aviz", "maison d'Aviz", "Haus Avis", "casato d'Aviz", "Ависская династия", "阿维斯王朝", "casa de Avís", "casa de Avis", 1385, 1580, [IberianPolityNames.Portugal]),
            IberianDynastyNames.Braganza => new("Domus Brigantina", "Οίκος της Μπραγκάνσα", "House of Braganza", "maison de Bragance", "Haus Braganza", "casato di Braganza", "династия Браганса", "布拉干萨王朝", "casa de Braganza", "casa de Bragança", 1640, 1910, [IberianPolityNames.Portugal]),
            IberianDynastyNames.Habsburg => new("Domus Habsburgensis Hispanica", "Ισπανικός Οίκος των Αψβούργων", "Spanish Habsburgs", "Habsbourg d'Espagne", "spanische Habsburger", "Asburgo di Spagna", "Испанские Габсбурги", "西班牙哈布斯堡王朝", "casa de Austria", "casa de Áustria", 1516, 1700, [IberianPolityNames.Spain, IberianPolityNames.Portugal]),
            IberianDynastyNames.Bourbon => new("Domus Borbonia Hispanica", "Ισπανικός Οίκος των Βουρβόνων", "Spanish House of Bourbon", "maison de Bourbon d'Espagne", "spanisches Haus Bourbon", "casato di Borbone di Spagna", "Испанские Бурбоны", "西班牙波旁王朝", "casa de Borbón de España", "casa de Bourbon de Espanha", 1700, null, [IberianPolityNames.Spain]),
            IberianDynastyNames.Bonaparte => new("Domus Bonaparte Hispanica", "Οίκος Βοναπάρτη στην Ισπανία", "House of Bonaparte in Spain", "maison Bonaparte en Espagne", "Haus Bonaparte in Spanien", "casato Bonaparte in Spagna", "Бонапарты в Испании", "西班牙波拿巴王朝", "casa de Bonaparte en España", "casa de Bonaparte em Espanha", 1808, 1813, [IberianPolityNames.Spain]),
            IberianDynastyNames.Savoy => new("Domus Sabauda Hispanica", "Οίκος της Σαβοΐας στην Ισπανία", "House of Savoy in Spain", "maison de Savoie en Espagne", "Haus Savoyen in Spanien", "casato di Savoia in Spagna", "Савойская династия в Испании", "西班牙萨伏依王朝", "casa de Saboya en España", "casa de Saboia em Espanha", 1870, 1873, [IberianPolityNames.Spain]),
            IberianDynastyNames.Umayyad => new("Dynastia Umaiadarum Cordubensis", "Δυναστεία των Ομεϋαδών της Κόρδοβας", "Umayyads of Córdoba", "Omeyyades de Cordoue", "Umayyaden von Córdoba", "Omàyyadi di Cordova", "Омейяды Кордовы", "科尔多瓦倭马亚王朝", "omeyas de Córdoba", "omíadas de Córdova", 756, 1031, [IberianPolityNames.EmirateOfCordoba, IberianPolityNames.CaliphateOfCordoba]),
            IberianDynastyNames.Almoravid => new("Dynastia Almoravidarum", "Δυναστεία των Αλμοραβιδών", "Almoravid dynasty", "dynastie almoravide", "Dynastie der Almoraviden", "dinastia almoravide", "династия Альморавидов", "穆拉比特王朝", "dinastía almorávide", "dinastia almorávida", 1090, 1147, [IberianPolityNames.AlmoravidAlAndalus]),
            IberianDynastyNames.Almohad => new("Dynastia Almohadarum", "Δυναστεία των Αλμοαδών", "Almohad dynasty", "dynastie almohade", "Dynastie der Almohaden", "dinastia almohade", "династия Альмохадов", "穆瓦希德王朝", "dinastía almohade", "dinastia almóada", 1146, 1248, [IberianPolityNames.AlmohadAlAndalus]),
            IberianDynastyNames.Nasrid => new("Dynastia Nasridarum", "Δυναστεία των Νασριδών", "Nasrid dynasty", "dynastie nasride", "Nasriden", "dinastia nasride", "династия Насридов", "纳斯里德王朝", "dinastía nazarí", "dinastia nasrida", 1238, 1492, [IberianPolityNames.EmirateOfGranada]),
            _ => throw new NotSupportedException($"The Iberian dynasty '{name}' is not supported."),
        };
}
