using System.Collections.Concurrent;

namespace Violty.Globalization;

/// <summary>
/// Identifies selected historical polities of Rus' and Russia, including the Soviet Union.
/// </summary>
/// <remarks>
/// Medieval Rus' is a shared historical heritage of several present-day peoples, not a synonym
/// for the modern Russian state. Its principalities coexisted and had changing relationships;
/// later Russian polities are not the sole successors of Rus'. Dates and political boundaries
/// are approximate. The catalog is selective and does not imply continuous sovereignty.
/// The 0x2x group identifies concurrent principalities and reserves 0x20; it does not imply
/// that one of those principalities was the overlord of the others.
/// </remarks>
public enum RussianPolityNames : byte
{
    /// <summary>
    /// Early Rus' (Русь; traditionally c. 862–882 CE), before the conventional beginning of Kyivan Rus'.
    /// </summary>
    EarlyRus = 0x10,

    /// <summary>
    /// Kyivan Rus' (Київська Русь / Киевская Русь / Кіеўская Русь; conventionally c. 882–1240 CE).
    /// </summary>
    /// <remarks>The conventional end does not imply that the principality of Kyiv disappeared in 1240.</remarks>
    KyivanRus = 0x11,

    /// <summary>
    /// Principality of Polotsk (Полацкае княства / Полоцьке князівство / Полоцкое княжество; c. 10th century–1307 CE).
    /// </summary>
    Polotsk = 0x21,

    /// <summary>
    /// Vladimir-Suzdal (Владимиро-Суздальское княжество / Володимиро-Суздальське князівство; c. 12th–14th centuries CE).
    /// </summary>
    VladimirSuzdal = 0x22,

    /// <summary>
    /// Galicia-Volhynia (Галицько-Волинське князівство / Галицко-Волынское княжество; 1199–1349 CE, approximately).
    /// </summary>
    /// <remarks>Royal coronation dates from 1253; the ending and partition of its territories are dated differently by sources.</remarks>
    GaliciaVolhynia = 0x23,

    /// <summary>
    /// Principality of Moscow (Московское княжество / Московське князівство / Маскоўскае княства; conventionally c. 1263–1547 CE).
    /// </summary>
    /// <remarks>Moscow began as a principality; the grand-princely title and the formation of a centralized state developed later.</remarks>
    Moscow = 0x30,

    /// <summary>
    /// Tsardom of Russia (Русское царство / Московське царство / Рускае царства; 1547–1721 CE as an imperial-title phase).
    /// </summary>
    TsardomOfRussia = 0x31,

    /// <summary>
    /// Russian Empire (Российская империя / Російська імперія / Расійская імперыя; 1721–1917 CE).
    /// </summary>
    RussianEmpire = 0x32,

    /// <summary>
    /// Russian Republic (Российская республика; 1917 CE), under the Provisional Government.
    /// </summary>
    /// <remarks>The republic was proclaimed in September, after the monarchy fell in March.</remarks>
    RussianRepublic = 0x40,

    /// <summary>
    /// Soviet Union (Союз Советских Социалистических Республик; 1922–1991 CE).
    /// </summary>
    /// <remarks>The union comprised multiple republics, not just Russia.</remarks>
    SovietUnion = 0x50,

    /// <summary>
    /// Russian Soviet Federative Socialist Republic (Российская Советская Федеративная Социалистическая Республика; 1917–1991 CE).
    /// </summary>
    /// <remarks>
    /// The Soviet government came to power in 1917; the federal republic was established in 1918.
    /// It was a constituent republic of the Soviet Union from 1922 to 1991, not a separate successor to it.
    /// </remarks>
    RussianSFSR = 0x51,

    /// <summary>
    /// Russian Federation (Российская Федерация; 1991 CE–present).
    /// </summary>
    /// <remarks>The Russian SFSR was renamed the Russian Federation in December 1991.</remarks>
    RussianFederation = 0x60,
}

/// <summary>
/// Identifies selected ruling houses of Rus' and Russia.
/// </summary>
/// <remarks>
/// The catalog is not exhaustive. Years give the overall recorded range of rule in associated
/// polities; one house need not rule every listed polity for the whole range. Rurikid branches
/// ruled contemporaneous principalities, and their dates and early genealogy are uncertain.
/// The Shuisky branch is listed separately from the other Rurikid rulers. The Romanov and
/// Holstein-Gottorp-Romanov entries distinguish the later maternal-line succession, although
/// the latter continued using the Romanov dynastic name. Some reigns and successions are contested.
/// </remarks>
public enum RussianDynastyNames
{
    /// <summary>
    /// Rurikid dynasty (Рюриковичі / Рюриковичи / Рурыкавічы; traditionally 862–1598 CE in the listed polities), excluding the separately listed Shuisky tsar.
    /// </summary>
    Rurikid = 0x101,

    /// <summary>
    /// Masovian Piasts (П'ясти / Пясты / Piastowie; c. 1325–1340 CE in Galicia-Volhynia), represented by Yuri II Boleslav.
    /// </summary>
    /// <remarks>Some sources date his accession to 1323; he was related to the previous ruling family through his mother.</remarks>
    MasovianPiast = 0x201,

    /// <summary>
    /// House of Godunov (Годунови / Годуновы / Гадуновы; 1598–1605 CE in the tsardom).
    /// </summary>
    Godunov = 0x301,

    /// <summary>
    /// House of Shuisky (Шуйські / Шуйские / Шуйскія; 1606–1610 CE in the tsardom), a Rurikid branch.
    /// </summary>
    Shuisky = 0x302,

    /// <summary>
    /// House of Romanov (Романови / Романовы / Раманавы; 1613–1762 CE), before the separately listed Holstein-Gottorp branch.
    /// </summary>
    /// <remarks>Elizabeth died in 1761 Old Style, corresponding to 1762 New Style.</remarks>
    Romanov = 0x401,

    /// <summary>
    /// House of Holstein-Gottorp-Romanov (Гольштейн-Готторп-Романови / Гольштейн-Готторп-Романовы; 1762–1917 CE).
    /// </summary>
    /// <remarks>
    /// Includes Catherine II, who ruled in her own right after Peter III was deposed.
    /// The Nordic Romanov entry describes the same dynastic house in Finland in 1809–1917.
    /// </remarks>
    HolsteinGottorpRomanov = 0x402,
}

public static partial class Dynasties
{
    private static readonly ConcurrentDictionary<RussianDynastyNames, RussianDynastyInfo> russianDynastyCache = new();

    /// <summary>
    /// Gets the historical information for a dynasty of Rus' or Russia.
    /// </summary>
    /// <param name="name">The dynasty to look up.</param>
    /// <returns>The cached historical information.</returns>
    /// <exception cref="NotSupportedException">The dynasty is not supported.</exception>
    /// <remarks>Year ranges are inclusive and may include interruptions or uncertain boundaries.</remarks>
    public static RussianDynastyInfo GetDynasty(this RussianDynastyNames name)
        => russianDynastyCache.GetOrAdd(name, CreateDynasty);

    private static RussianDynastyInfo CreateDynasty(RussianDynastyNames name)
        => name switch
        {
            RussianDynastyNames.Rurikid => new("Dynastia Ruricidarum", "Δυναστεία των Ρουρικιδών", "Rurikid dynasty", "dynastie des Riourikides", "Dynastie der Rurikiden", "dinastia dei Rjurikidi", "династия Рюриковичей", "留里克王朝", "династія Рюриковичів", "дынастыя Рурыкавічаў", "dynastia Rurykowiczów", 862, 1598, [RussianPolityNames.EarlyRus, RussianPolityNames.KyivanRus, RussianPolityNames.Polotsk, RussianPolityNames.VladimirSuzdal, RussianPolityNames.GaliciaVolhynia, RussianPolityNames.Moscow, RussianPolityNames.TsardomOfRussia]),
            RussianDynastyNames.MasovianPiast => new("Domus Piastorum Masoviensis", "Οίκος των Πιαστ της Μαζοβίας", "Masovian Piasts", "Piast de Mazovie", "masowische Piasten", "Piast di Masovia", "мазовецкие Пясты", "马佐夫舍皮亚斯特家族", "мазовецькі П'ясти", "мазавецкія Пясты", "Piastowie mazowieccy", 1325, 1340, [RussianPolityNames.GaliciaVolhynia]),
            RussianDynastyNames.Godunov => new("Domus Godunov", "Οίκος των Γκοντουνόφ", "House of Godunov", "maison Godounov", "Haus Godunow", "casato dei Godunov", "династия Годуновых", "戈东诺夫王朝", "династія Годунових", "дынастыя Гадуновых", "dynastia Godunowów", 1598, 1605, [RussianPolityNames.TsardomOfRussia]),
            RussianDynastyNames.Shuisky => new("Domus Suisciana", "Οίκος των Σούισκι", "House of Shuisky", "maison Chouïski", "Haus Schuiski", "casato degli Šujskij", "династия Шуйских", "舒伊斯基王朝", "династія Шуйських", "дынастыя Шуйскіх", "dynastia Szujskich", 1606, 1610, [RussianPolityNames.TsardomOfRussia]),
            RussianDynastyNames.Romanov => new("Domus Romanov", "Οίκος των Ρομανόφ", "House of Romanov", "maison Romanov", "Haus Romanow", "casato dei Romanov", "династия Романовых", "罗曼诺夫王朝", "династія Романових", "дынастыя Раманавых", "dynastia Romanowów", 1613, 1762, [RussianPolityNames.TsardomOfRussia, RussianPolityNames.RussianEmpire]),
            RussianDynastyNames.HolsteinGottorpRomanov => new("Domus Holsatiae Gottorpensis Romanov", "Οίκος Χολστάιν-Γκότορπ-Ρομανόφ", "House of Holstein-Gottorp-Romanov", "maison de Holstein-Gottorp-Romanov", "Haus Holstein-Gottorp-Romanow", "casato di Holstein-Gottorp-Romanov", "династия Гольштейн-Готторп-Романовых", "荷尔斯泰因-戈托普-罗曼诺夫王朝", "династія Гольштейн-Готторп-Романових", "дынастыя Гальштэйн-Готарп-Раманавых", "dynastia Holstein-Gottorp-Romanowów", 1762, 1917, [RussianPolityNames.RussianEmpire]),
            _ => throw new NotSupportedException($"The Rus' or Russian dynasty '{name}' is not supported."),
        };
}
