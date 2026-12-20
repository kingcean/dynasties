using System.Collections.Concurrent;

﻿namespace Violty.Globalization;

/// <summary>
/// Identifies selected early medieval kingdoms founded by Germanic peoples and related successor states.
/// </summary>
/// <remarks>
/// The groupings are historical rather than claims of uniform ethnicity or political subordination.
/// Dates are approximate and kingdoms were not necessarily independent throughout their existence.
/// </remarks>
public enum GermaniPolityNames : byte
{
    /// <summary>
    /// Frankish Kingdom (Regnum Francorum; conventionally c. 481–843 CE).
    /// </summary>
    FrankishKingdom = 0x10,

    /// <summary>
    /// West Francia (Francia occidentalis; conventionally 843–987 CE).
    /// </summary>
    WestFrancia = 0x11,

    /// <summary>
    /// Middle Francia (Francia media; 843–855 CE).
    /// </summary>
    MiddleFrancia = 0x12,

    /// <summary>
    /// East Francia (Francia orientalis; conventionally 843–911 CE).
    /// </summary>
    EastFrancia = 0x13,

    /// <summary>
    /// Visigothic Kingdom (Regnum Visigothorum; c. 418–711 CE).
    /// </summary>
    VisigothicKingdom = 0x20,

    /// <summary>
    /// Ostrogothic Kingdom in Italy (Regnum Ostrogothorum; 493–553 CE).
    /// </summary>
    OstrogothicKingdom = 0x30,

    /// <summary>
    /// Kingdom of the Vandals and Alans in North Africa (Regnum Vandalorum et Alanorum; 439–534 CE).
    /// </summary>
    VandalKingdom = 0x40,

    /// <summary>
    /// Suebi Kingdom in Galicia (Regnum Sueborum; 409–585 CE).
    /// </summary>
    SuebicKingdom = 0x50,

    /// <summary>
    /// Burgundian Kingdom (Regnum Burgundionum; c. 443–534 CE), based in the Rhône valley.
    /// </summary>
    BurgundianKingdom = 0x60,

    /// <summary>
    /// Lombard Kingdom in Italy (Regnum Langobardorum; 568–774 CE).
    /// </summary>
    LombardKingdom = 0x70,

    /// <summary>
    /// Kingdom of Kent (Cantwara rīce; c. 5th–9th centuries CE).
    /// </summary>
    Kent = 0x80,

    /// <summary>
    /// Kingdom of Sussex (Sūþseaxna rīce; c. 5th–9th centuries CE).
    /// </summary>
    Sussex = 0x81,

    /// <summary>
    /// Kingdom of Essex (Ēastseaxna rīce; c. 6th–9th centuries CE).
    /// </summary>
    Essex = 0x82,

    /// <summary>
    /// Kingdom of East Anglia (Ēastengla rīce; c. 6th–9th centuries CE).
    /// </summary>
    EastAnglia = 0x83,

    /// <summary>
    /// Kingdom of Wessex (Westseaxna rīce; c. 6th–10th centuries CE).
    /// </summary>
    Wessex = 0x84,

    /// <summary>
    /// Kingdom of Mercia (Miercna rīce; c. 6th–10th centuries CE).
    /// </summary>
    Mercia = 0x85,

    /// <summary>
    /// Kingdom of Northumbria (Norþhymbra rīce; c. 7th–10th centuries CE), with interruptions.
    /// </summary>
    Northumbria = 0x86,

    /// <summary>
    /// Kingdom of Bernicia (Bernice; c. 6th–7th centuries CE), later part of Northumbria.
    /// </summary>
    Bernicia = 0x87,

    /// <summary>
    /// Kingdom of Deira (Dēira; c. 6th–7th centuries CE), later part of Northumbria.
    /// </summary>
    Deira = 0x88,

    /// <summary>
    /// Anglo-Saxon Kingdom of England (Englaland; conventionally 927–1066 CE), with interruptions.
    /// </summary>
    AngloSaxonEngland = 0x89,

    /// <summary>
    /// Gepid Kingdom (Regnum Gepidarum; c. 5th–567 CE).
    /// </summary>
    GepidKingdom = 0x90,
}

/// <summary>
/// Identifies ruling dynasties of Germanic and related successor kingdoms.
/// </summary>
/// <remarks>
/// Values group Frankish, migration-period continental and North African, and British kingdoms for convenience.
/// These overlapping groups do not imply descent or political subordination. A dynasty may rule multiple
/// kingdoms and need not rule continuously. Names are historiographical, not necessarily official designations.
/// </remarks>
public enum GermaniDynastyNames
{
    /// <summary>
    /// Merovingian dynasty (Dynastia Merovingorum; c. 481–751 CE).
    /// </summary>
    Merovingian = 0x101,

    /// <summary>
    /// Carolingian dynasty (Dynastia Carolingorum; 751–987 CE across Frankish kingdoms).
    /// </summary>
    Carolingian = 0x102,

    /// <summary>
    /// Robertian dynasty (Dynastia Robertinorum; 888–987 CE in West Francia, with interruptions, including Hugh Capet).
    /// </summary>
    Robertian = 0x111,

    /// <summary>
    /// Balt dynasty (Dynastia Balthorum; 418–531 CE in the Visigothic kingdom, with interruptions).
    /// </summary>
    Balt = 0x211,

    /// <summary>
    /// Family of Leovigild (Familia Leovigildi; 568–603 CE in the Visigothic kingdom).
    /// </summary>
    Leovigild = 0x212,

    /// <summary>
    /// Amal dynasty (Dynastia Amalorum; 493–536 CE in Italy and 511–526 CE among the Visigoths).
    /// </summary>
    Amal = 0x221,

    /// <summary>
    /// Hasding dynasty (Dynastia Hasdingorum; 439–534 CE in North Africa).
    /// </summary>
    Hasding = 0x231,

    /// <summary>
    /// Family of Hermeric (Familia Hermerici; c. 409–456 CE in the Suebi kingdom).
    /// </summary>
    Hermeric = 0x241,

    /// <summary>
    /// Gibichung dynasty (Dynastia Gibichungorum; c. 443–534 CE in Burgundy); its early genealogy is uncertain.
    /// </summary>
    Gibichung = 0x251,

    /// <summary>
    /// Gausian dynasty (Dynastia Gausiana; 568–572 CE in Italy).
    /// </summary>
    Gausian = 0x261,

    /// <summary>
    /// House of Cleph (Familia Clephonis; 572–590 CE, with an interruption).
    /// </summary>
    Cleph = 0x262,

    /// <summary>
    /// Bavarian branch of the Agilolfings (Dynastia Agilolfingorum; c. 616–712 CE in Lombard Italy, with interruptions).
    /// </summary>
    Agilolfing = 0x263,

    /// <summary>
    /// Harodingian dynasty (Dynastia Harodingorum; 636–653 CE in Lombard Italy).
    /// </summary>
    Harodingian = 0x264,

    /// <summary>
    /// Family of Ansprand (Familia Ansprandi; 712–744 CE in Lombard Italy).
    /// </summary>
    Ansprand = 0x265,

    /// <summary>
    /// Family of Pemmo (Familia Pemmonis; 744–756 CE in Lombard Italy).
    /// </summary>
    Pemmo = 0x266,

    /// <summary>
    /// Family of Thurisind (Familia Turisindi; c. 548–567 CE in the Gepid kingdom).
    /// </summary>
    Thurisind = 0x271,

    /// <summary>
    /// Oiscingas of Kent (Oiscingas; traditionally c. 488–764 CE); early genealogy and dates are uncertain.
    /// </summary>
    Oiscingas = 0x301,

    /// <summary>
    /// House of Sledd of Essex (Familia Sledd; c. 587–825 CE); its early genealogy and dates are uncertain.
    /// </summary>
    Sledd = 0x321,

    /// <summary>
    /// Wuffingas of East Anglia (Wuffingas; traditionally c. 571–749 CE); early genealogy is uncertain.
    /// </summary>
    Wuffingas = 0x331,

    /// <summary>
    /// House of Wessex (Cerdicingas; traditionally c. 519–1066 CE, with interruptions); early genealogy is uncertain.
    /// </summary>
    HouseOfWessex = 0x341,

    /// <summary>
    /// Iclingas of Mercia (Iclingas; c. 626–796 CE, with interruptions); earlier genealogy is uncertain.
    /// </summary>
    Iclingas = 0x351,

    /// <summary>
    /// House of Ida of Bernicia (Familia Idae; traditionally c. 547–705 CE, with interruptions).
    /// </summary>
    HouseOfIda = 0x371,

    /// <summary>
    /// House of Ælla of Deira (Familia Aellae; traditionally c. 560–651 CE, with interruptions).
    /// </summary>
    HouseOfAella = 0x381,

    /// <summary>
    /// House of Denmark (1013–1042 CE in England, with an interruption).
    /// </summary>
    HouseOfDenmark = 0x391,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<GermaniDynastyNames, GermaniDynastyInfo> germaniDynastyCache = new();

    /// <summary>
    /// Gets the historical information for a Germanic dynasty.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Dates are inclusive year ranges and may include interruptions.</remarks>
    public static GermaniDynastyInfo GetDynasty(this GermaniDynastyNames name)
        => germaniDynastyCache.GetOrAdd(name, CreateGermaniDynasty);

    private static GermaniDynastyInfo CreateGermaniDynasty(GermaniDynastyNames name)
        => name switch
        {
            GermaniDynastyNames.Merovingian => new("Dynastia Merovingorum", "Δυναστεία των Μεροβιγγείων", "Merovingian dynasty", "dynastie mérovingienne", "Dynastie der Merowinger", "dinastia merovingia", "династия Меровингов", "墨洛温王朝", 481, 751, [GermaniPolityNames.FrankishKingdom]),
            GermaniDynastyNames.Carolingian => new("Dynastia Carolingorum", "Δυναστεία των Καρολιδών", "Carolingian dynasty", "dynastie carolingienne", "Dynastie der Karolinger", "dinastia carolingia", "династия Каролингов", "加洛林王朝", 751, 987, [GermaniPolityNames.FrankishKingdom, GermaniPolityNames.WestFrancia, GermaniPolityNames.MiddleFrancia, GermaniPolityNames.EastFrancia]),
            GermaniDynastyNames.Robertian => new("Dynastia Robertinorum", "Δυναστεία των Ροβερτιδών", "Robertian dynasty", "dynastie robertienne", "Dynastie der Robertiner", "dinastia robertingia", "династия Робертинов", "罗贝尔家族", 888, 987, [GermaniPolityNames.WestFrancia]),
            GermaniDynastyNames.Balt => new("Dynastia Balthorum", "Δυναστεία των Βαλθών", "Balt dynasty", "dynastie des Balthes", "Dynastie der Balten", "dinastia dei Balti", "династия Балтов", "巴尔特王朝", 418, 531, [GermaniPolityNames.VisigothicKingdom]),
            GermaniDynastyNames.Leovigild => new("Familia Leovigildi", "Οικογένεια του Λεοβιγίλδου", "Family of Leovigild", "famille de Léovigild", "Familie des Leovigild", "famiglia di Leovigildo", "семья Леовигильда", "利奥维吉尔德家族", 568, 603, [GermaniPolityNames.VisigothicKingdom]),
            GermaniDynastyNames.Amal => new("Dynastia Amalorum", "Δυναστεία των Αμαλών", "Amal dynasty", "dynastie des Amales", "Dynastie der Amaler", "dinastia degli Amali", "династия Амалов", "阿马尔王朝", 493, 536, [GermaniPolityNames.OstrogothicKingdom, GermaniPolityNames.VisigothicKingdom]),
            GermaniDynastyNames.Hasding => new("Dynastia Hasdingorum", "Δυναστεία των Ασδίγγων", "Hasding dynasty", "dynastie des Hasdings", "Dynastie der Hasdingen", "dinastia degli Asdingi", "династия Хасдингов", "哈斯丁家族", 439, 534, [GermaniPolityNames.VandalKingdom]),
            GermaniDynastyNames.Hermeric => new("Familia Hermerici", "Οικογένεια του Ερμερίχου", "Family of Hermeric", "famille d'Herméric", "Familie des Hermerich", "famiglia di Ermerico", "семья Гермериха", "赫尔梅里克家族", 409, 456, [GermaniPolityNames.SuebicKingdom]),
            GermaniDynastyNames.Gibichung => new("Dynastia Gibichungorum", "Δυναστεία των Γιβιχούνγων", "Gibichung dynasty", "dynastie des Gibichung", "Dynastie der Gibichungen", "dinastia dei Gibicunghi", "династия Гибихунгов", "吉比琼家族", 443, 534, [GermaniPolityNames.BurgundianKingdom]),
            GermaniDynastyNames.Gausian => new("Dynastia Gausiana", "Δυναστεία των Γαυσιανών", "Gausian dynasty", "dynastie gausienne", "Dynastie der Gausen", "dinastia gausiana", "династия Гаузов", "高斯家族", 568, 572, [GermaniPolityNames.LombardKingdom]),
            GermaniDynastyNames.Cleph => new("Familia Clephonis", "Οικογένεια του Κλέφου", "House of Cleph", "famille de Cleph", "Familie des Cleph", "famiglia di Clefi", "семья Клефа", "克莱夫家族", 572, 590, [GermaniPolityNames.LombardKingdom]),
            GermaniDynastyNames.Agilolfing => new("Dynastia Agilolfingorum", "Δυναστεία των Αγιλολφιδών", "Agilolfing dynasty", "dynastie des Agilolfinges", "Dynastie der Agilolfinger", "dinastia degli Agilolfingi", "династия Агилольфингов", "阿吉洛尔芬家族", 616, 712, [GermaniPolityNames.LombardKingdom]),
            GermaniDynastyNames.Harodingian => new("Dynastia Harodingorum", "Δυναστεία των Αροδίνγκων", "Harodingian dynasty", "dynastie des Harodinges", "Dynastie der Harodinger", "dinastia degli Arodingi", "династия Хародингов", "哈罗丁家族", 636, 653, [GermaniPolityNames.LombardKingdom]),
            GermaniDynastyNames.Ansprand => new("Familia Ansprandi", "Οικογένεια του Ανσπράνδου", "Family of Ansprand", "famille d'Ansprand", "Familie des Ansprand", "famiglia di Ansprando", "семья Анспранда", "安斯普兰德家族", 712, 744, [GermaniPolityNames.LombardKingdom]),
            GermaniDynastyNames.Pemmo => new("Familia Pemmonis", "Οικογένεια του Πέμμο", "Family of Pemmo", "famille de Pemmo", "Familie des Pemmo", "famiglia di Pemmone", "семья Пеммо", "佩莫家族", 744, 756, [GermaniPolityNames.LombardKingdom]),
            GermaniDynastyNames.Oiscingas => new("Dynastia Oiscingorum", "Δυναστεία των Οισκινγκών", "Oiscingas dynasty", "dynastie des Oiscingas", "Dynastie der Oiscingas", "dinastia degli Oiscingas", "династия Ойскингов", "奥伊斯克家族", 488, 764, [GermaniPolityNames.Kent]),
            GermaniDynastyNames.Sledd => new("Familia Sledd", "Οικογένεια του Σλεντ", "House of Sledd", "famille de Sledd", "Familie des Sledd", "famiglia di Sledd", "семья Следда", "斯莱德家族", 587, 825, [GermaniPolityNames.Essex]),
            GermaniDynastyNames.Wuffingas => new("Dynastia Wuffingorum", "Δυναστεία των Ουφινγκών", "Wuffingas dynasty", "dynastie des Wuffingas", "Dynastie der Wuffinger", "dinastia dei Wuffingas", "династия Вуффингов", "乌法家族", 571, 749, [GermaniPolityNames.EastAnglia]),
            GermaniDynastyNames.HouseOfWessex => new("Dynastia Westsaxonum", "Δυναστεία του Ουέσσεξ", "House of Wessex", "maison de Wessex", "Haus Wessex", "casato di Wessex", "Уэссекская династия", "威塞克斯王朝", 519, 1066, [GermaniPolityNames.Wessex, GermaniPolityNames.Kent, GermaniPolityNames.Sussex, GermaniPolityNames.Essex, GermaniPolityNames.AngloSaxonEngland]),
            GermaniDynastyNames.Iclingas => new("Dynastia Iclingorum", "Δυναστεία των Ικλινγκών", "Iclingas dynasty", "dynastie des Iclingas", "Dynastie der Iclinge", "dinastia degli Iclingas", "династия Иклингов", "伊克林家族", 626, 796, [GermaniPolityNames.Mercia]),
            GermaniDynastyNames.HouseOfIda => new("Familia Idae", "Οικογένεια του Ίντα", "House of Ida", "maison d'Ida", "Haus Idas", "casato di Ida", "дом Иды", "伊达家族", 547, 705, [GermaniPolityNames.Bernicia, GermaniPolityNames.Northumbria, GermaniPolityNames.Deira]),
            GermaniDynastyNames.HouseOfAella => new("Familia Aellae", "Οικογένεια του Έλλα", "House of Ælla of Deira", "maison d'Ælle de Deira", "Haus Ællas von Deira", "casato di Ælla di Deira", "дом Эллы Дейрского", "德伊勒埃拉家族", 560, 651, [GermaniPolityNames.Deira, GermaniPolityNames.Northumbria]),
            GermaniDynastyNames.HouseOfDenmark => new("Dynastia Danorum", "Δυναστεία της Δανίας", "House of Denmark", "maison de Danemark", "Haus Dänemark", "casato di Danimarca", "датская династия", "丹麦王朝", 1013, 1042, [GermaniPolityNames.AngloSaxonEngland]),
            GermaniDynastyNames.Thurisind => new("Familia Turisindi", "Οικογένεια του Θουρισίνδου", "Family of Thurisind", "famille de Thurisind", "Familie des Thurisind", "famiglia di Turisindo", "семья Туризинда", "图里辛德家族", 548, 567, [GermaniPolityNames.GepidKingdom]),
            _ => throw new NotSupportedException($"The Germanic dynasty '{name}' is not supported."),
        };
}
