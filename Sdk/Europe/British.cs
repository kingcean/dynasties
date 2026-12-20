using System.Collections.Concurrent;

namespace Violty.Globalization;

/// <summary>
/// Identifies selected historical polities of Britain, Ireland, and the United Kingdom.
/// </summary>
/// <remarks>
/// Entries may overlap or describe phases of a continuing state. England includes the earlier Anglo-Saxon
/// period represented by <see cref="GermaniPolityNames.AngloSaxonEngland"/>. A shared monarch before
/// 1707 did not make England and Scotland a single kingdom. The value 0x13 is reserved for Wales;
/// its medieval kingdoms are not represented as a single polity.
/// </remarks>
public enum BritishPolityNames : byte
{
    /// <summary>
    /// Kingdom of England (conventionally 927–1707 CE), including its earlier Anglo-Saxon period with interruptions.
    /// </summary>
    England = 0x11,

    /// <summary>
    /// Kingdom of Scotland (Alba; conventionally c. 843–1707 CE).
    /// </summary>
    Scotland = 0x12,

    /// <summary>
    /// Kingdom of Ireland (1542–1801 CE), united with Great Britain in 1801.
    /// </summary>
    Irelan = 0x14,

    /// <summary>
    /// Kingdom of Great Britain (1707–1801 CE), formed by the union of England and Scotland.
    /// </summary>
    Britain = 0x20,

    /// <summary>
    /// United Kingdom (1801 CE–present), including its changing territorial and constitutional phases.
    /// </summary>
    UK = 0x30,
}

/// <summary>
/// Identifies selected royal houses of England, Scotland, and their successor kingdoms.
/// </summary>
/// <remarks>Dates cover rule within the listed polities and may include interruptions, contested reigns, or overlapping branches. House of Windsor is the continuing name adopted in 1917 by the British branch of Saxe-Coburg and Gotha.</remarks>
public enum BritishDynastyNames
{
    /// <summary>
    /// House of Wessex (Cerdicingas; 927–1066 CE in England), with interruptions.
    /// </summary>
    Wessex = 0x101,

    /// <summary>
    /// House of Denmark (1013–1042 CE in England), with an interruption.
    /// </summary>
    Denmark = 0x102,

    /// <summary>
    /// House of Godwin (1066 CE in England).
    /// </summary>
    Godwin = 0x103,

    /// <summary>
    /// House of Normandy (1066–1135 CE in England).
    /// </summary>
    Normandy = 0x104,

    /// <summary>
    /// House of Blois (1135–1154 CE in England), during a disputed succession.
    /// </summary>
    Blois = 0x105,

    /// <summary>
    /// House of Plantagenet (1154–1399 CE in England), excluding the Lancaster and York branches listed separately.
    /// </summary>
    Plantagenet = 0x106,

    /// <summary>
    /// House of Lancaster (1399–1471 CE in England), a Plantagenet branch with an interruption.
    /// </summary>
    Lancaster = 0x107,

    /// <summary>
    /// House of York (1461–1485 CE in England), a Plantagenet branch with an interruption.
    /// </summary>
    York = 0x108,

    /// <summary>
    /// House of Tudor (1485–1603 CE in England).
    /// </summary>
    Tudor = 0x109,

    /// <summary>
    /// House of Alpin (Clann Chináeda; traditionally c. 843–1034 CE in Scotland); the early chronology is uncertain.
    /// </summary>
    Alpin = 0x200,

    /// <summary>
    /// House of Dunkeld (Dùn Chailleann; 1034–1290 CE in Scotland), with interruptions.
    /// </summary>
    Dunkeld = 0x201,

    /// <summary>
    /// House of Moray (1040–1058 CE in Scotland), a historiographical grouping of related rulers.
    /// </summary>
    Moray = 0x204,

    /// <summary>
    /// House of Balliol (1292–1296 CE in Scotland).
    /// </summary>
    Balliol = 0x202,

    /// <summary>
    /// House of Bruce (1306–1371 CE in Scotland).
    /// </summary>
    Bruce = 0x203,

    /// <summary>
    /// House of Stuart (Stewart; 1371–1714 CE), in Scotland and later England, Ireland, and Great Britain, with interruptions.
    /// </summary>
    Stuart = 0x301,

    /// <summary>
    /// House of Orange-Nassau (1689–1702 CE in England, Scotland, and Ireland).
    /// </summary>
    OrangeNassau = 0x302,

    /// <summary>
    /// House of Hanover (1714–1901 CE in Great Britain and the United Kingdom).
    /// </summary>
    Hanover = 0x303,

    /// <summary>
    /// House of Saxe-Coburg and Gotha (1901–1917 CE in the United Kingdom), before its British branch adopted the name Windsor.
    /// </summary>
    SaxeCoburgGotha = 0x304,

    /// <summary>
    /// House of Windsor (1917 CE–present in the United Kingdom).
    /// </summary>
    Windsor = 0x305,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<BritishDynastyNames, BritishDynastyInfo> britishDynastyCache = new();

    /// <summary>
    /// Gets the historical information for a British dynasty.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Dates are inclusive year ranges and may include interruptions or overlapping branches.</remarks>
    public static BritishDynastyInfo GetDynasty(this BritishDynastyNames name)
        => britishDynastyCache.GetOrAdd(name, CreateBritishDynasty);

    private static BritishDynastyInfo CreateBritishDynasty(BritishDynastyNames name)
        => name switch
        {
            BritishDynastyNames.Wessex => new("Domus Westsaxonum", "Οίκος του Ουέσσεξ", "House of Wessex", "maison de Wessex", "Haus Wessex", "casato di Wessex", "Уэссекская династия", "威塞克斯王朝", "Teach Wessex", "Tŷ Wessex", 927, 1066, [BritishPolityNames.England]),
            BritishDynastyNames.Denmark => new("Domus Danorum", "Οίκος της Δανίας", "House of Denmark", "maison de Danemark", "Haus Dänemark", "casato di Danimarca", "датская династия", "丹麦王朝", "Teach na Danmhairge", "Tŷ Denmarc", 1013, 1042, [BritishPolityNames.England]),
            BritishDynastyNames.Godwin => new("Domus Godwini", "Οίκος του Γκόντουιν", "House of Godwin", "maison de Godwin", "Haus Godwin", "casato di Godwin", "дом Годвина", "戈德温家族", "Teach Godwin", "Tŷ Godwin", 1066, 1066, [BritishPolityNames.England]),
            BritishDynastyNames.Normandy => new("Domus Normanniae", "Οίκος της Νορμανδίας", "House of Normandy", "maison de Normandie", "Haus Normandie", "casato di Normandia", "Нормандская династия", "诺曼底王朝", "Teach na Normainne", "Tŷ Normandi", 1066, 1135, [BritishPolityNames.England]),
            BritishDynastyNames.Blois => new("Domus Blesensis", "Οίκος του Μπλουά", "House of Blois", "maison de Blois", "Haus Blois", "casato di Blois", "Блуаский дом", "布卢瓦家族", "Teach Blois", "Tŷ Blois", 1135, 1154, [BritishPolityNames.England]),
            BritishDynastyNames.Plantagenet => new("Domus Plantagenetorum", "Οίκος των Πλανταγενετών", "House of Plantagenet", "maison Plantagenêt", "Haus Plantagenet", "casato dei Plantageneti", "династия Плантагенетов", "金雀花王朝", "Teach Plantagenet", "Tŷ Plantagenet", 1154, 1399, [BritishPolityNames.England]),
            BritishDynastyNames.Lancaster => new("Domus Lancastriae", "Οίκος του Λάνκαστερ", "House of Lancaster", "maison de Lancastre", "Haus Lancaster", "casato di Lancaster", "Ланкастерская династия", "兰开斯特王朝", "Teach Lancaster", "Tŷ Lancaster", 1399, 1471, [BritishPolityNames.England]),
            BritishDynastyNames.York => new("Domus Eboracensis", "Οίκος της Υόρκης", "House of York", "maison d'York", "Haus York", "casato di York", "Йоркская династия", "约克王朝", "Teach York", "Tŷ Iorc", 1461, 1485, [BritishPolityNames.England]),
            BritishDynastyNames.Tudor => new("Domus Tudor", "Οίκος των Τυδώρ", "House of Tudor", "maison Tudor", "Haus Tudor", "casato Tudor", "династия Тюдоров", "都铎王朝", "Teach na dTúdarach", "Tŷ'r Tuduriaid", 1485, 1603, [BritishPolityNames.England, BritishPolityNames.Irelan]),
            BritishDynastyNames.Alpin => new("Domus Alpini", "Οίκος του Αλπίν", "House of Alpin", "maison d'Alpin", "Haus Alpin", "casato di Alpin", "династия Альпинов", "阿尔平王朝", "Teach Alpin", "Tŷ Alpin", 843, 1034, [BritishPolityNames.Scotland]),
            BritishDynastyNames.Dunkeld => new("Domus Dunkeldensis", "Οίκος του Ντάνκελντ", "House of Dunkeld", "maison de Dunkeld", "Haus Dunkeld", "casato di Dunkeld", "Данкельдская династия", "邓凯尔德王朝", "Teach Dunkeld", "Tŷ Dunkeld", 1034, 1290, [BritishPolityNames.Scotland]),
            BritishDynastyNames.Moray => new("Domus Moraviensis", "Οίκος του Μόρεϊ", "House of Moray", "maison de Moray", "Haus Moray", "casato di Moray", "дом Морея", "马里家族", "Teach Moray", "Tŷ Moray", 1040, 1058, [BritishPolityNames.Scotland]),
            BritishDynastyNames.Balliol => new("Domus Balliol", "Οίκος των Μπάλιολ", "House of Balliol", "maison de Balliol", "Haus Balliol", "casato di Balliol", "дом Баллиолов", "巴里奥尔家族", "Teach Balliol", "Tŷ Balliol", 1292, 1296, [BritishPolityNames.Scotland]),
            BritishDynastyNames.Bruce => new("Domus Brus", "Οίκος των Μπρους", "House of Bruce", "maison de Bruce", "Haus Bruce", "casato di Bruce", "дом Брюсов", "布鲁斯王朝", "Teach Bruce", "Tŷ Bruce", 1306, 1371, [BritishPolityNames.Scotland]),
            BritishDynastyNames.Stuart => new("Domus Stuartorum", "Οίκος των Στιούαρτ", "House of Stuart", "maison Stuart", "Haus Stuart", "casato degli Stuart", "династия Стюартов", "斯图亚特王朝", "Teach Stíobhart", "Tŷ Stuart", 1371, 1714, [BritishPolityNames.Scotland, BritishPolityNames.England, BritishPolityNames.Irelan, BritishPolityNames.Britain]),
            BritishDynastyNames.OrangeNassau => new("Domus Arausionensis Nassoviana", "Οίκος της Οράγγης-Νασσάου", "House of Orange-Nassau", "maison d'Orange-Nassau", "Haus Oranien-Nassau", "casato d'Orange-Nassau", "Оранско-Нассауский дом", "奥兰治-拿骚家族", "Teach Orange-Nassau", "Tŷ Orange-Nassau", 1689, 1702, [BritishPolityNames.England, BritishPolityNames.Scotland, BritishPolityNames.Irelan]),
            BritishDynastyNames.Hanover => new("Domus Hannoverana", "Οίκος του Αννοβέρου", "House of Hanover", "maison de Hanovre", "Haus Hannover", "casato di Hannover", "Ганноверская династия", "汉诺威王朝", "Teach Hannover", "Tŷ Hanover", 1714, 1901, [BritishPolityNames.Britain, BritishPolityNames.UK]),
            BritishDynastyNames.SaxeCoburgGotha => new("Domus Saxo-Coburgensis et Gothana", "Οίκος της Σαξονίας-Κοβούργου και Γκότα", "House of Saxe-Coburg and Gotha", "maison de Saxe-Cobourg et Gotha", "Haus Sachsen-Coburg und Gotha", "casato di Sassonia-Coburgo-Gotha", "Саксен-Кобург-Готская династия", "萨克森-科堡-哥达王朝", "Teach Saxe-Coburg agus Gotha", "Tŷ Saxe-Coburg a Gotha", 1901, 1917, [BritishPolityNames.UK]),
            BritishDynastyNames.Windsor => new("Domus Windsor", "Οίκος των Ουίνδσορ", "House of Windsor", "maison Windsor", "Haus Windsor", "casato di Windsor", "Виндзорская династия", "温莎王朝", "Teach Windsor", "Tŷ Windsor", 1917, null, [BritishPolityNames.UK]),
            _ => throw new NotSupportedException($"The British dynasty '{name}' is not supported."),
        };
}
