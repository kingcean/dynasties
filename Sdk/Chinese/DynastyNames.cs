using System;
using System.Collections.Generic;

namespace Violty.Globalization;

/// <summary>
/// Identifies dynasties and historical states of Chinese empire sphere.
/// </summary>
public enum SinosphereDynastyNames
{
    /// <summary>
    /// Shun (舜虞; c. 2255–2205 BCE).
    /// </summary>
    Shun = 0x1000,

    /// <summary>
    /// Xia (夏; c. 2070–1600 BCE).
    /// </summary>
    Xia = 0x2000,

    /// <summary>
    /// Shang (商; c. 1600–1046 BCE).
    /// </summary>
    Shang = 0x3000,

    /// <summary>
    /// Gija Joseon (箕子朝鲜 / 기자조선; c. 1122-194 BCE).
    /// </summary>
    GijaJoseon = 0x3A00,

    /// <summary>
    /// Western Zhou (西周; 1046–771 BCE).
    /// </summary>
    WesternZhou = 0x4000,

    /// <summary>
    /// Eastern Zhou (东周; 770–256 BCE).
    /// </summary>
    EasternZhou = 0x4100,

    /// <summary>
    /// Qin (秦; 221–206 BCE).
    /// </summary>
    Qin = 0x5000,

    /// <summary>
    /// Zhang Chu (张楚; 209–208 BCE), established during the revolt against Qin.
    /// </summary>
    ZhangChu = 0x5F01,

    /// <summary>
    /// Western Chu (西楚; 206–202 BCE), established after the fall of Qin by a leader of the anti-Qin forces.
    /// </summary>
    WesternChu = 0x5F02,

    /// <summary>
    /// Western Han (西汉; 202 BCE–9 CE).
    /// </summary>
    WesternHan = 0x6000,

    /// <summary>
    /// Xin dynasty (新朝; 9–23 CE).
    /// </summary>
    Xin = 0x6100,

    /// <summary>
    /// Xuanhan (玄汉; also known as the Gengshi regime 更始政权; 23–25 CE).
    /// </summary>
    GengshiHan = 0x6200,

    /// <summary>
    /// Eastern Han (东汉; 25–220 CE).
    /// </summary>
    EasternHan = 0x6300,

    /// <summary>
    /// Wiman Joseon (卫满朝鲜 / 위만조선; 194-108 BCE).
    /// </summary>
    WimanJoseon = 0x6400,

    /// <summary>
    /// Goguryeo (高句丽 / 고구려 / Koguryŏ; 37 BCE–668 CE).
    /// </summary>
    Goguryeo = 0x6510,

    /// <summary>
    /// Baekje (百济 / 백제 / Paekche; 18 BCE–660 CE).
    /// </summary>
    Baekje = 0x6520,

    /// <summary>
    /// Silla (新罗 / 신라 / Silla; 57 BCE–935 CE).
    /// </summary>
    Silla = 0x6530,

    /// <summary>
    /// Gaya (伽倻 / 가야 / Kaya Confederacy; 42–562 CE).
    /// </summary>
    Gaya = 0x6540,

    /// <summary>
    /// Trung sisters (征氏政权; 40–43 CE).
    /// </summary>
    TrungSisters = 0x6610,

    /// <summary>
    /// Cao Wei (曹魏; 220–265 CE).
    /// </summary>
    CaoWei = 0x6710,

    /// <summary>
    /// Shu Han (蜀汉; 221–263 CE).
    /// </summary>
    ShuHan = 0x6720,

    /// <summary>
    /// Eastern Wu (东吴; 222–280 CE).
    /// </summary>
    EasternWu = 0x6730,

    /// <summary>
    /// Western Jin (西晋; 265–316 CE).
    /// </summary>
    WesternJin = 0x7000,

    /// <summary>
    /// Eastern Jin (东晋; 317–420 CE).
    /// </summary>
    EasternJin = 0x7200,

    /// <summary>
    /// Former Liang (前凉; 320–376 CE).
    /// </summary>
    FormerLiang = 0x7401,

    /// <summary>
    /// Later Liang (后凉; one of the Sixteen Kingdoms; 386–403 CE).
    /// </summary>
    LaterLiangOfSixteenKingdoms = 0x7402,

    /// <summary>
    /// Southern Liang (南凉; 397–414 CE).
    /// </summary>
    SouthernLiang = 0x7403,

    /// <summary>
    /// Western Liang (西凉; 400–421 CE).
    /// </summary>
    WesternLiang = 0x7404,

    /// <summary>
    /// Northern Liang (北凉; 397–439 CE).
    /// </summary>
    NorthernLiang = 0x7405,

    /// <summary>
    /// Former Yan (前燕; 337–370 CE).
    /// </summary>
    FormerYan = 0x7411,

    /// <summary>
    /// Later Yan (后燕; 384–407 CE).
    /// </summary>
    LaterYan = 0x7412,

    /// <summary>
    /// Western Yan (西燕; 384–394 CE).
    /// </summary>
    WesternYan = 0x7413,

    /// <summary>
    /// Southern Yan (南燕; 398–410 CE).
    /// </summary>
    SouthernYan = 0x7414,

    /// <summary>
    /// Northern Yan (北燕; 407–436 CE).
    /// </summary>
    NorthernYan = 0x7415,

    /// <summary>
    /// Former Qin (前秦; 351–394 CE).
    /// </summary>
    FormerQin = 0x7421,

    /// <summary>
    /// Later Qin (后秦; 384–417 CE).
    /// </summary>
    LaterQin = 0x7422,

    /// <summary>
    /// Western Qin (西秦; 385–431 CE).
    /// </summary>
    WesternQin = 0x7423,

    /// <summary>
    /// Former Zhao (前赵; 304–329 CE).
    /// </summary>
    FormerZhao = 0x7431,

    /// <summary>
    /// Later Zhao (后赵; 319–351 CE).
    /// </summary>
    LaterZhao = 0x7432,

    /// <summary>
    /// Cheng Han (成汉; 304–347 CE).
    /// </summary>
    ChengHan = 0x7441,

    /// <summary>
    /// Helian Xia (胡夏; 407–431 CE).
    /// </summary>
    HelianXia = 0x7451,

    /// <summary>
    /// Ran Wei (冉魏; 350–352 CE).
    /// </summary>
    RanWei = 0x7461,

    /// <summary>
    /// Dai (代国; 310–376 CE).
    /// </summary>
    Dai = 0x7471,

    /// <summary>
    /// Liu Song (刘宋; 420–479 CE).
    /// </summary>
    LiuSong = 0x8001,

    /// <summary>
    /// Southern Qi (南齐; 479–502 CE).
    /// </summary>
    SouthernQi = 0x8002,

    /// <summary>
    /// Liang (梁; 502–557 CE).
    /// </summary>
    Liang = 0x8003,

    /// <summary>
    /// Chen (陈; 557–589 CE).
    /// </summary>
    Chen = 0x8004,

    /// <summary>
    /// Northern Wei (北魏; 386–534 CE).
    /// </summary>
    NorthernWei = 0x8011,

    /// <summary>
    /// Eastern Wei (东魏; 534–550 CE).
    /// </summary>
    EasternWei = 0x8012,

    /// <summary>
    /// Western Wei (西魏; 535–557 CE).
    /// </summary>
    WesternWei = 0x8013,

    /// <summary>
    /// Northern Qi (北齐; 550–577 CE).
    /// </summary>
    NorthernQi = 0x8014,

    /// <summary>
    /// Northern Zhou (北周; 557–581 CE).
    /// </summary>
    NorthernZhou = 0x8015,

    /// <summary>
    /// Early Ly (前李朝 / 万春 / Nhà Tiền Lý; 544-602 CE).
    /// </summary>
    EarlyLy = 0x8100,

    /// <summary>
    /// Sui (隋; 581–618 CE).
    /// </summary>
    Sui = 0x9000,

    /// <summary>
    /// Tang (唐; 618–907 CE).
    /// </summary>
    Tang = 0xA000,

    /// <summary>
    /// Wu Zhou (武周; 690–705 CE).
    /// </summary>
    WuZhou = 0xA010,

    /// <summary>
    /// Tibetan (吐蕃; 618-842 CE).
    /// </summary>
    Tibetan = 0xA100,

    /// <summary>
    /// Balhae (渤海 / 振國 / 발해 / Bohai; 698–926 CE).
    /// </summary>
    Balhae = 0xA200,

    /// <summary>
    /// Nanzhao (南诏; 738–902 CE).
    /// </summary>
    Nanzhao = 0xA300,

    /// <summary>
    /// Later Baekje (后百济 / 후백제; 900-936 CE).
    /// </summary>
    LaterBaekje = 0xA410,

    /// <summary>
    /// Later Goguryeo (后高句丽 / 후고구려; 901-918 CE).
    /// </summary>
    LaterGoguryeo = 0xA420,

    /// <summary>
    /// Later Liang (后梁; 907–923 CE).
    /// </summary>
    LaterLiang = 0xB001,

    /// <summary>
    /// Later Tang (后唐; 923–936 CE).
    /// </summary>
    LaterTang = 0xB002,

    /// <summary>
    /// Later Jin (后晋; one of the Five Dynasties; 936–947 CE).
    /// </summary>
    LaterJinOfFiveDynasties = 0xB003,

    /// <summary>
    /// Later Han (后汉; 947–951 CE).
    /// </summary>
    LaterHan = 0xB004,

    /// <summary>
    /// Later Zhou (后周; 951–960 CE).
    /// </summary>
    LaterZhou = 0xB005,

    /// <summary>
    /// Yang Wu (杨吴; 902–937 CE).
    /// </summary>
    YangWu = 0xB011,

    /// <summary>
    /// Southern Tang (南唐; 937–975 CE).
    /// </summary>
    SouthernTang = 0xB012,

    /// <summary>
    /// Former Shu (前蜀; 907–925 CE).
    /// </summary>
    FormerShu = 0xB013,

    /// <summary>
    /// Later Shu (后蜀; 934–965 CE).
    /// </summary>
    LaterShu = 0xB014,

    /// <summary>
    /// Wuyue (吴越; 907–978 CE).
    /// </summary>
    Wuyue = 0xB015,

    /// <summary>
    /// Min (闽; 909–945 CE).
    /// </summary>
    Min = 0xB016,

    /// <summary>
    /// Ma Chu (马楚; 907–951 CE).
    /// </summary>
    Chu = 0xB017,

    /// <summary>
    /// Southern Han (南汉; 917–971 CE).
    /// </summary>
    SouthernHan = 0xB018,

    /// <summary>
    /// Jingnan (荆南; also known as Nanping 南平; 924–963 CE).
    /// </summary>
    Jingnan = 0xB019,

    /// <summary>
    /// Northern Han (北汉; 951–979 CE).
    /// </summary>
    NorthernHan = 0xB01A,

    /// <summary>
    /// Northern Song (北宋; 960–1127 CE).
    /// </summary>
    NorthernSong = 0xC000,

    /// <summary>
    /// Southern Song (南宋; 1127–1279 CE).
    /// </summary>
    SouthernSong = 0xC100,

    /// <summary>
    /// Khitan (契丹; 916–947 CE) and Liao (辽; 9476–1125 CE).
    /// </summary>
    Liao = 0xC200,

    /// <summary>
    /// Western Liao (西辽 / Qara Khitai; 1124–1218 CE).
    /// </summary>
    WesternLiao = 0xC201,

    /// <summary>
    /// Goryeo (高丽 / 고려; 918-1392 CE).
    /// </summary>
    Goryeo = 0xC300,

    /// <summary>
    /// Dali (大理; 937–1253 CE).
    /// </summary>
    Dali = 0xC400,

    /// <summary>
    /// Ngo (吴 / Nhà Ngô; 939-965 CE).
    /// </summary>
    Ngo = 0xC500,

    /// <summary>
    /// Dinh (丁 / Nhà Đinh; 968-980 CE).
    /// </summary>
    Dinh = 0xC510,

    /// <summary>
    /// Early Le (前黎 / Nhà Tiền Lê; 980-1009 CE).
    /// </summary>
    EarlyLe = 0xC520,

    /// <summary>
    /// Ly (李 / Nhà Lý; 1009-1225 CE).
    /// </summary>
    Ly = 0xC600,

    /// <summary>
    /// Western Xia (西夏; 1038–1227 CE).
    /// </summary>
    WesternXia = 0xC700,

    /// <summary>
    /// Jin (金; 1115–1234 CE).
    /// </summary>
    Jin = 0xC800,

    /// <summary>
    /// Tran (陈 / Nhà Trần; 1225-1400 CE).
    /// </summary>
    Tran = 0xC900,

    /// <summary>
    /// Yuan (元; 1271–1368 CE).
    /// </summary>
    Yuan = 0xD000,

    /// <summary>
    /// Golden Horde (钦察汗国 / 金帐汗国; c. 1240–1502 CE), one of the Mongol khanates.
    /// </summary>
    GoldenHorde = 0xD010,

    /// <summary>
    /// Chagatai Khanate (察合台汗国; 1225–1347 CE), one of the Mongol khanates before its division.
    /// </summary>
    ChagataiKhanate = 0xD020,

    /// <summary>
    /// Ilkhanate (伊儿汗国; 1256–1335 CE), one of the Mongol khanates.
    /// </summary>
    Ilkhanate = 0xD030,

    /// <summary>
    /// Han Song (韩宋; 1355–1366 CE), a Red Turban state established during the late Yuan rebellion.
    /// </summary>
    HanSong = 0xDE01,

    /// <summary>
    /// Northern Yuan (北元; 1368–1635 CE), the Mongol regime that continued after the fall of the Yuan dynasty in China.
    /// </summary>
    NorthernYuan = 0xDF00,

    /// <summary>
    /// Ming (明; 1368–1644 CE).
    /// </summary>
    Ming = 0xE000,

    /// <summary>
    /// Joseon (朝鲜 / 조선; 1392-1897 CE) and Korea Empire (大韩帝国 / 대한제국; 1897-1910 CE)
    /// </summary>
    Joseon = 0xE100,

    /// <summary>
    /// Ho (胡 / Nhà Hồ; 1400-1407 CE).
    /// </summary>
    Ho = 0xE200,

    /// <summary>
    /// Later Tran (后陈 / Nhà Hậu Trần; 1407-1413 CE).
    /// </summary>
    LaterTran = 0xE210,

    /// <summary>
    /// Primitive Le (后黎前期 / 初黎 / Nhà Lê sơ; 1428-1527 CE).
    /// </summary>
    PrimitiveLe = 0xE300,

    /// <summary>
    /// Mac (莫 / Nhà Mạc; 1527-1592 CE).
    /// </summary>
    Mac = 0xE310,

    /// <summary>
    /// Restored Le (后黎后期 / 黎中兴 / Nhà Lê trung hưng; 1533-1789 CE).
    /// </summary>
    RestoredLe = 0xE320,

    /// <summary>
    /// Great Shun (大顺; 1644–1645 CE), established by Li Zicheng, whose forces captured the Ming capital.
    /// </summary>
    GreatShun = 0xEE01,

    /// <summary>
    /// Great Xi (大西; 1644–1647 CE), established by Zhang Xianzhong during the late Ming uprisings.
    /// </summary>
    GreatXi = 0xEE02,

    /// <summary>
    /// Southern Ming (南明; 1644–1662 CE), the Ming loyalist regimes established after the fall of Beijing.
    /// </summary>
    SouthernMing = 0xEF00,

    /// <summary>
    /// Zheng Ming (郑明 / 明郑; 1661–1683 CE), the Zheng family regime in Taiwan.
    /// </summary>
    ZhengMing = 0xEF10,

    /// <summary>
    /// Later Jin (后金; 1616–1636 CE), the Jurchen state that preceded the Qing dynasty; distinct from the Later Jin (后晋) of 936–947 CE.
    /// </summary>
    LaterJin = 0xEFFF,

    /// <summary>
    /// Qing (清; 1636–1912 CE).
    /// </summary>
    Qing = 0xF000,

    /// <summary>
    /// Taiping Heavenly Kingdom (太平天国; 1851–1864 CE), an anti-Qing rebel state.
    /// </summary>
    TaipingHeavenlyKingdom = 0xF010,

    /// <summary>
    /// Dzungar Khanate (准噶尔汗国; 1634–1758 CE).
    /// </summary>
    DzungarKhanate = 0xF100,

    /// <summary>
    /// Tay Son (西山 / Nhà Tây Sơn; 1778-1802 CE).
    /// </summary>
    TaySon = 0xF200,

    /// <summary>
    /// Nguyen (阮 / Nhà Nguyễn; 1802-1945 CE).
    /// </summary>
    Nguyen = 0xF300,

    /// <summary>
    /// Yuan Shikai’s monarchy (洪宪帝制复辟; 1915–1916 CE), a brief attempt to restore monarchy in the Republic of China.
    /// </summary>
    Hongxian = 0xFA00,

    /// <summary>
    /// Manchukuo (满洲国 / Manchurian State; 1932–1945 CE), a puppet state established by Japan in Northeast China.
    /// </summary>
    Manchukuo = 0xFB10,
}

/// <summary>
/// The polity relationship type to Chinese empire.
/// </summary>
public enum ChineseHistoricalPolityType : byte
{
    /// <summary>
    /// Unknown polity type.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// A dynasty that brought the territories treated as the core of China for the period under a single central government.
    /// </summary>
    UnifiedDynasty = 1,

    /// <summary>
    /// One of several rival or parallel polities during a period of political division, when no single dynasty unified the core territories.
    /// </summary>
    CoexistingPolity = 2,

    /// <summary>
    /// A distinct polity that controlled a region while a unified dynasty existed elsewhere. The term describes coexistence in time and does not imply subordination to that dynasty.
    /// </summary>
    RegionalPolityUnderUnification = 3,

    /// <summary>
    /// A polity within a larger realm that retained meaningful control over its internal affairs while remaining subject to a higher authority.
    /// </summary>
    SemiAutonomousPolity = 4,

    /// <summary>
    /// A polity outside a dynasty’s direct administration that maintained a tributary relationship with it.
    /// </summary>
    ExternalTributaryPolity = 5,

    /// <summary>
    /// A polity that nominally acknowledged another ruler's suzerainty while exercising its own government, without necessarily being administered by or paying tribute to that ruler.
    /// </summary>
    NominallySubjectPolity = 6,

    /// <summary>
    /// A polity established by an uprising that failed to consolidate its rule and collapsed after a brief period.
    /// </summary>
    ShortLivedRebelPolity = 7,

    /// <summary>
    /// Other polity type.
    /// </summary>
    Other = 15,
}
