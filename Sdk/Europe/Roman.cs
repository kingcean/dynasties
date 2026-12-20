using System.Collections.Concurrent;

﻿namespace Violty.Globalization;

/// <summary>
/// Identifies Roman historical polities and related states.
/// </summary>
/// <remarks>
/// These identifiers describe historical states or phases, not necessarily separate or continuously
/// independent states. Byzantine is an alternative name for Eastern Roman. The modern city of Rome
/// and the Holy Roman Empire are not included.
/// </remarks>
public enum RomanPolityNames
{
    /// <summary>
    /// Roman Kingdom (Regnum Romanum; traditionally c. 753–509 BCE).
    /// </summary>
    RomanKingdom = 0x10,

    /// <summary>
    /// Roman Republic (Res publica Romana; 509–27 BCE).
    /// </summary>
    RomanRepublic = 0x20,

    /// <summary>
    /// Roman Empire (Imperium Romanum; conventionally from 27 BCE).
    /// </summary>
    RomanEmpire = 0x30,

    /// <summary>
    /// Western Roman Empire (Imperium Romanum Occidentale; conventionally 395–476 CE).
    /// </summary>
    WesternRomanEmpire = 0x31,

    /// <summary>
    /// Byzantine or Eastern Roman Empire (Imperium Romanum / Βασιλεία Ῥωμαίων; conventionally 395–1453 CE).
    /// </summary>
    ByzantineEmpire = 0x32,

    /// <summary>
    /// Empire of Nicaea (Imperium Romanum / Βασιλεία Ῥωμαίων; 1204–1261 CE), an Eastern Roman successor state.
    /// </summary>
    EmpireOfNicaea = 0x33,

    /// <summary>
    /// Latin Empire of Constantinople (Imperium Romaniae; 1204–1261 CE), a crusader state.
    /// </summary>
    LatinEmpire = 0x34,
}

/// <summary>
/// Identifies Roman ruling dynasties.
/// </summary>
/// <remarks>
/// Values in 0x1xx represent Roman imperial dynasties spanning the undivided empire or its
/// eastern and western administrations; 0x2xx represents later Eastern Roman dynasties.
/// Ranges group entries for identification, not exclusive territories or uninterrupted rule.
/// Dates and dynastic classifications can vary by source. Dynasty names in the summaries are
/// historiographical labels, not necessarily contemporary official designations.
/// </remarks>
public enum RomanDynastyNames
{
    /// <summary>
    /// Julio-Claudian dynasty (Dynastia Iulio-Claudia; 27 BCE–68 CE).
    /// </summary>
    JulioClaudian = 0x101,

    /// <summary>
    /// Flavian dynasty (Dynastia Flavia; 69–96 CE).
    /// </summary>
    Flavian = 0x102,

    /// <summary>
    /// Nerva-Antonine dynasty (Dynastia Nervae et Antoninorum; 96–192 CE), including adoptive succession.
    /// </summary>
    NervaAntonine = 0x103,

    /// <summary>
    /// Severan dynasty (Dynastia Severorum; 193–235 CE), with an interruption in 217–218.
    /// </summary>
    Severan = 0x104,

    /// <summary>
    /// Gordian dynasty (Dynastia Gordianorum; 238–244 CE), with an interruption in 238.
    /// </summary>
    Gordian = 0x105,

    /// <summary>
    /// Constantinian dynasty (Dynastia Constantiniana; 306–363 CE).
    /// </summary>
    Constantinian = 0x106,

    /// <summary>
    /// Valentinian dynasty (Dynastia Valentiniana; 364–392 CE, or later under broader classifications).
    /// </summary>
    Valentinian = 0x107,

    /// <summary>
    /// Theodosian dynasty (Dynastia Theodosiana; 379–457 CE), with rulers in both east and west.
    /// </summary>
    Theodosian = 0x108,

    /// <summary>
    /// Leonid dynasty (Dynastia Leonis / Δυναστεία του Λέοντος; 457–518 CE).
    /// </summary>
    Leonid = 0x201,

    /// <summary>
    /// Justinian dynasty (Dynastia Iustiniana / Δυναστεία του Ιουστινιανού; 518–602 CE).
    /// </summary>
    Justinian = 0x202,

    /// <summary>
    /// Heraclian dynasty (Dynastia Heracliana / Δυναστεία του Ηρακλείου; 610–711 CE), with interruptions.
    /// </summary>
    Heraclian = 0x203,

    /// <summary>
    /// Isaurian dynasty (Dynastia Isaurica / Ισαυρική δυναστεία; 717–802 CE), also called the Syrian dynasty.
    /// </summary>
    Isaurian = 0x204,

    /// <summary>
    /// Nikephorian dynasty (Dynastia Nicephori / Δυναστεία του Νικηφόρου; 802–813 CE).
    /// </summary>
    Nikephorian = 0x205,

    /// <summary>
    /// Amorian dynasty (Dynastia Amoriensis / Δυναστεία του Αμορίου; 820–867 CE).
    /// </summary>
    Amorian = 0x206,

    /// <summary>
    /// Macedonian dynasty (Dynastia Macedonica / Μακεδονική δυναστεία; 867–1056 CE).
    /// </summary>
    Macedonian = 0x207,

    /// <summary>
    /// Doukas dynasty (Dynastia Ducarum / Δυναστεία των Δουκών; 1059–1078 CE), with interruptions.
    /// </summary>
    Doukas = 0x208,

    /// <summary>
    /// Komnenos dynasty (Dynastia Comnenorum / Δυναστεία των Κομνηνών; 1057–1059 and 1081–1185 CE).
    /// </summary>
    Komnenos = 0x209,

    /// <summary>
    /// Angelos dynasty (Dynastia Angelorum / Δυναστεία των Αγγέλων; 1185–1204 CE).
    /// </summary>
    Angelos = 0x20A,

    /// <summary>
    /// Laskaris dynasty (Dynastia Lascaridum / Δυναστεία των Λασκάρεων; 1204–1261 CE), ruling in Nicaea.
    /// </summary>
    Laskaris = 0x20B,

    /// <summary>
    /// Palaiologos dynasty (Dynastia Palaeologorum / Δυναστεία των Παλαιολόγων; 1259–1453 CE), ruling in Nicaea before 1261.
    /// </summary>
    Palaiologos = 0x20C,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<RomanDynastyNames, RomanDynastyInfo> romanDynastyCache = new();

    /// <summary>
    /// Gets the historical information for a Roman dynasty.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Dates are inclusive year ranges and may include interruptions. Dynasty names are modern historiographical designations.</remarks>
    public static RomanDynastyInfo GetDynasty(this RomanDynastyNames name)
        => romanDynastyCache.GetOrAdd(name, CreateRomanDynasty);

    private static RomanDynastyInfo CreateRomanDynasty(RomanDynastyNames name)
        => name switch
        {
            RomanDynastyNames.JulioClaudian => new("Dynastia Iulio-Claudia", "Ιουλιοκλαυδιανή δυναστεία", "Julio-Claudian dynasty", "dynastie julio-claudienne", "julisch-claudische Dynastie", "dinastia giulio-claudia", "династия Юлиев — Клавдиев", "儒略-克劳狄王朝", -27, 68, [RomanPolityNames.RomanEmpire]),
            RomanDynastyNames.Flavian => new("Dynastia Flavia", "Δυναστεία των Φλαβίων", "Flavian dynasty", "dynastie des Flaviens", "flavische Dynastie", "dinastia flavia", "династия Флавиев", "弗拉维王朝", 69, 96, [RomanPolityNames.RomanEmpire]),
            RomanDynastyNames.NervaAntonine => new("Dynastia Nervae et Antoninorum", "Δυναστεία των Νέρβα-Αντωνίνων", "Nerva-Antonine dynasty", "dynastie des Nerva-Antonins", "nervisch-antoninische Dynastie", "dinastia nerva-antonina", "династия Нервов — Антонинов", "涅尔瓦-安敦尼王朝", 96, 192, [RomanPolityNames.RomanEmpire]),
            RomanDynastyNames.Severan => new("Dynastia Severorum", "Δυναστεία των Σεβήρων", "Severan dynasty", "dynastie des Sévères", "severische Dynastie", "dinastia dei Severi", "династия Северов", "塞维鲁王朝", 193, 235, [RomanPolityNames.RomanEmpire]),
            RomanDynastyNames.Gordian => new("Dynastia Gordianorum", "Δυναστεία των Γορδιανών", "Gordian dynasty", "dynastie des Gordiens", "gordianische Dynastie", "dinastia dei Gordiani", "династия Гордианов", "戈尔迪安王朝", 238, 244, [RomanPolityNames.RomanEmpire]),
            RomanDynastyNames.Constantinian => new("Dynastia Constantiniana", "Δυναστεία του Κωνσταντίνου", "Constantinian dynasty", "dynastie constantinienne", "konstantinische Dynastie", "dinastia costantiniana", "династия Константина", "君士坦丁王朝", 306, 363, [RomanPolityNames.RomanEmpire]),
            RomanDynastyNames.Valentinian => new("Dynastia Valentiniana", "Δυναστεία του Βαλεντινιανού", "Valentinian dynasty", "dynastie valentinienne", "valentinianische Dynastie", "dinastia valentiniana", "династия Валентиниана", "瓦伦提尼安王朝", 364, 392, [RomanPolityNames.RomanEmpire]),
            RomanDynastyNames.Theodosian => new("Dynastia Theodosiana", "Δυναστεία του Θεοδοσίου", "Theodosian dynasty", "dynastie théodosienne", "theodosianische Dynastie", "dinastia teodosiana", "династия Феодосия", "狄奥多西王朝", 379, 457, [RomanPolityNames.RomanEmpire, RomanPolityNames.WesternRomanEmpire, RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Leonid => new("Dynastia Leonis", "Δυναστεία του Λέοντος", "Leonid dynasty", "dynastie léonide", "leonidische Dynastie", "dinastia leonide", "династия Льва", "利奥王朝", 457, 518, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Justinian => new("Dynastia Iustiniana", "Δυναστεία του Ιουστινιανού", "Justinian dynasty", "dynastie justinienne", "justinianische Dynastie", "dinastia giustinianea", "династия Юстиниана", "查士丁尼王朝", 518, 602, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Heraclian => new("Dynastia Heracliana", "Δυναστεία του Ηρακλείου", "Heraclian dynasty", "dynastie héraclide", "herakleische Dynastie", "dinastia eracliana", "династия Ираклия", "希拉克略王朝", 610, 711, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Isaurian => new("Dynastia Isaurica", "Ισαυρική δυναστεία", "Isaurian dynasty", "dynastie isaurienne", "isaurische Dynastie", "dinastia isaurica", "Исаврийская династия", "伊苏里亚王朝", 717, 802, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Nikephorian => new("Dynastia Nicephori", "Δυναστεία του Νικηφόρου", "Nikephorian dynasty", "dynastie nicéphorienne", "nikephorische Dynastie", "dinastia niceforiana", "династия Никифора", "尼基弗鲁斯王朝", 802, 813, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Amorian => new("Dynastia Amoriensis", "Δυναστεία του Αμορίου", "Amorian dynasty", "dynastie amorienne", "amorische Dynastie", "dinastia amoriana", "Аморийская династия", "阿摩里亚王朝", 820, 867, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Macedonian => new("Dynastia Macedonica", "Μακεδονική δυναστεία", "Macedonian dynasty", "dynastie macédonienne", "makedonische Dynastie", "dinastia macedone", "Македонская династия", "马其顿王朝", 867, 1056, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Doukas => new("Dynastia Ducarum", "Δυναστεία των Δουκών", "Doukas dynasty", "dynastie des Doukas", "Dynastie der Dukai", "dinastia dei Ducas", "династия Дук", "杜卡斯王朝", 1059, 1078, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Komnenos => new("Dynastia Comnenorum", "Δυναστεία των Κομνηνών", "Komnenos dynasty", "dynastie des Comnènes", "Dynastie der Komnenen", "dinastia dei Comneni", "династия Комнинов", "科穆宁王朝", 1057, 1185, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Angelos => new("Dynastia Angelorum", "Δυναστεία των Αγγέλων", "Angelos dynasty", "dynastie des Anges", "Dynastie der Angeloi", "dinastia degli Angeli", "династия Ангелов", "安格洛斯王朝", 1185, 1204, [RomanPolityNames.ByzantineEmpire]),
            RomanDynastyNames.Laskaris => new("Dynastia Lascaridum", "Δυναστεία των Λασκάρεων", "Laskaris dynasty", "dynastie des Lascaris", "Dynastie der Laskariden", "dinastia dei Lascaris", "династия Ласкарисов", "拉斯卡里斯王朝", 1204, 1261, [RomanPolityNames.EmpireOfNicaea]),
            RomanDynastyNames.Palaiologos => new("Dynastia Palaeologorum", "Δυναστεία των Παλαιολόγων", "Palaiologos dynasty", "dynastie des Paléologues", "Dynastie der Palaiologen", "dinastia dei Paleologi", "династия Палеологов", "巴列奥略王朝", 1259, 1453, [RomanPolityNames.EmpireOfNicaea, RomanPolityNames.ByzantineEmpire]),
            _ => throw new NotSupportedException($"The Roman dynasty '{name}' is not supported."),
        };
}
