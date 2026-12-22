using System.Globalization;

namespace Violty.Globalization;

public static partial class Dynasties
{
    /// <summary>
    /// Provides reign-title and historical information for Western Han (西汉), a Chinese dynasty.
    /// </summary>
    public class WesternHanInfo : BaseChineseDynastyInfo<WesternHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternHanInfo"/> class.
        /// </summary>
        internal WesternHanInfo()
            : base("西汉", "Western Han", "汉", -202, 9, [ImperialChinaPeriods.Han])
        {
            RegisterHistoriographicalDesignation("ko", "전한");
            RegisterHistoriographicalDesignation("mn", "Баруун Хань");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ฮั่นตะวันตก");
            RegisterHistoriographicalDesignation("vi", "Tây Hán");
            RegisterHistoriographicalDesignation("ja", "前漢");
            RegisterHistoriographicalDesignation("ru", "Западная Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WesternHan;

        /// <inheritdoc />
        public override ReignTitleInfo<WesternHanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建元" or "jianyuan" => WesternHanReignTitles.Jianyuan,
                "元光" or "yuanguang" => WesternHanReignTitles.Yuanguang,
                "元朔" or "yuanshuo" => WesternHanReignTitles.Yuanshuo,
                "元狩" => WesternHanReignTitles.Yuanshou,
                "yuanshou" or "元寿" or "yuanshouemperorping" => WesternHanReignTitles.YuanshouEmperorPing,
                "元鼎" or "yuanding" => WesternHanReignTitles.Yuanding,
                "元封" => WesternHanReignTitles.Yuanfeng,
                "yuanfeng" or "元凤" or "yuanfengemperorzhao" => WesternHanReignTitles.YuanfengEmperorZhao,
                "太初" or "taichu" => WesternHanReignTitles.Taichu,
                "天汉" or "tianhan" => WesternHanReignTitles.Tianhan,
                "太始" or "taishi" => WesternHanReignTitles.Taishi,
                "征和" or "zhenghe" => WesternHanReignTitles.Zhenghe,
                "后元" or "houyuan" => WesternHanReignTitles.Houyuan,
                "始元" or "shiyuan" => WesternHanReignTitles.Shiyuan,
                "元平" or "yuanping" => WesternHanReignTitles.Yuanping,
                "本始" or "benshi" => WesternHanReignTitles.Benshi,
                "地节" or "dijie" => WesternHanReignTitles.Dijie,
                "元康" or "yuankang" => WesternHanReignTitles.Yuankang,
                "神爵" or "shenjue" => WesternHanReignTitles.Shenjue,
                "五凤" or "wufeng" => WesternHanReignTitles.Wufeng,
                "甘露" or "ganlu" => WesternHanReignTitles.Ganlu,
                "黄龙" or "huanglong" => WesternHanReignTitles.Huanglong,
                "初元" or "chuyuan" => WesternHanReignTitles.Chuyuan,
                "永光" or "yongguang" => WesternHanReignTitles.Yongguang,
                "建昭" or "jianzhao" => WesternHanReignTitles.Jianzhao,
                "竟宁" or "jingning" => WesternHanReignTitles.Jingning,
                "建始" or "jianshi" => WesternHanReignTitles.Jianshi,
                "河平" or "heping" => WesternHanReignTitles.Heping,
                "阳朔" or "yangshuo" => WesternHanReignTitles.Yangshuo,
                "鸿嘉" or "hongjia" => WesternHanReignTitles.Hongjia,
                "永始" or "yongshi" => WesternHanReignTitles.Yongshi,
                "元延" or "yuanyan" => WesternHanReignTitles.Yuanyan,
                "绥和" or "suihe" => WesternHanReignTitles.Suihe,
                "建平" or "jianping" => WesternHanReignTitles.Jianping,
                "元始" or "yuanshi" => WesternHanReignTitles.Yuanshi,
                "居摄" or "jushe" => WesternHanReignTitles.Jushe,
                "初始" or "chushi" => WesternHanReignTitles.Chushi,
                _ => throw CreateOutOfReignTitleException<WesternHanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WesternHanReignTitles>? CreateReignTitle(WesternHanReignTitles key)
        {
            return key switch
            {
                WesternHanReignTitles.Jianyuan => new(key, "建元", -140, -135),
                WesternHanReignTitles.Yuanguang => new(key, "元光", -134, -129),
                WesternHanReignTitles.Yuanshuo => new(key, "元朔", -128, -123),
                WesternHanReignTitles.Yuanshou => new(key, "元狩", -122, -117),
                WesternHanReignTitles.Yuanding => new(key, "元鼎", -116, -111),
                WesternHanReignTitles.Yuanfeng => new(key, "元封", -110, -105),
                WesternHanReignTitles.Taichu => new(key, "太初", -104, -101),
                WesternHanReignTitles.Tianhan => new(key, "天汉", -100, -97),
                WesternHanReignTitles.Taishi => new(key, "太始", -96, -93),
                WesternHanReignTitles.Zhenghe => new(key, "征和", -92, -89),
                WesternHanReignTitles.Houyuan => new(key, "后元", -88, -87),
                WesternHanReignTitles.Shiyuan => new(key, "始元", -86, -80),
                WesternHanReignTitles.YuanfengEmperorZhao => new(key, "元凤", -80, -75),
                WesternHanReignTitles.Yuanping => new(key, "元平", -74, -74),
                WesternHanReignTitles.Benshi => new(key, "本始", -73, -70),
                WesternHanReignTitles.Dijie => new(key, "地节", -69, -66),
                WesternHanReignTitles.Yuankang => new(key, "元康", -65, -62),
                WesternHanReignTitles.Shenjue => new(key, "神爵", -61, -58),
                WesternHanReignTitles.Wufeng => new(key, "五凤", -57, -54),
                WesternHanReignTitles.Ganlu => new(key, "甘露", -53, -50),
                WesternHanReignTitles.Huanglong => new(key, "黄龙", -49, -49),
                WesternHanReignTitles.Chuyuan => new(key, "初元", -48, -44),
                WesternHanReignTitles.Yongguang => new(key, "永光", -43, -39),
                WesternHanReignTitles.Jianzhao => new(key, "建昭", -38, -34),
                WesternHanReignTitles.Jingning => new(key, "竟宁", -33, -33),
                WesternHanReignTitles.Jianshi => new(key, "建始", -32, -29),
                WesternHanReignTitles.Heping => new(key, "河平", -28, -25),
                WesternHanReignTitles.Yangshuo => new(key, "阳朔", -24, -21),
                WesternHanReignTitles.Hongjia => new(key, "鸿嘉", -20, -17),
                WesternHanReignTitles.Yongshi => new(key, "永始", -16, -13),
                WesternHanReignTitles.Yuanyan => new(key, "元延", -12, -9),
                WesternHanReignTitles.Suihe => new(key, "绥和", -8, -7),
                WesternHanReignTitles.Jianping => new(key, "建平", -6, -3),
                WesternHanReignTitles.YuanshouEmperorPing => new(key, "元寿", -2, -1),
                WesternHanReignTitles.Yuanshi => new(key, "元始", 1, 5),
                WesternHanReignTitles.Jushe => new(key, "居摄", 6, 8),
                WesternHanReignTitles.Chushi => new(key, "初始", 8, 8),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for Xin (新), a Chinese dynasty.
    /// </summary>
    public class XinInfo : BaseChineseDynastyInfo<XinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XinInfo"/> class.
        /// </summary>
        internal XinInfo()
            : base("新", "Xin", "新", 9, 23, [ImperialChinaPeriods.Han])
        {
            RegisterHistoriographicalDesignation("ko", "신나라");
            RegisterHistoriographicalDesignation("mn", "Шинь улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ซิน");
            RegisterHistoriographicalDesignation("vi", "Nhà Tân");
            RegisterHistoriographicalDesignation("ja", "新");
            RegisterHistoriographicalDesignation("ru", "Синь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Xin;

        /// <inheritdoc />
        public override ReignTitleInfo<XinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "始建国" or "shijianguo" => XinReignTitles.Shijianguo,
                "天凤" or "tianfeng" => XinReignTitles.Tianfeng,
                "地皇" or "dihuang" => XinReignTitles.Dihuang,
                _ => throw CreateOutOfReignTitleException<XinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<XinReignTitles>? CreateReignTitle(XinReignTitles key)
        {
            return key switch
            {
                XinReignTitles.Shijianguo => new(key, "始建国", 9, 13),
                XinReignTitles.Tianfeng => new(key, "天凤", 14, 19),
                XinReignTitles.Dihuang => new(key, "地皇", 20, 23),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for Xuanhan (玄汉), a Chinese dynasty.
    /// </summary>
    public class XuanhanInfo : BaseChineseDynastyInfo<XuanhanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XuanhanInfo"/> class.
        /// </summary>
        internal XuanhanInfo()
            : base("玄汉", "Xuanhan", "汉", 23, 25, [ImperialChinaPeriods.Han])
        {
            RegisterHistoriographicalDesignation("ko", "현한");
            RegisterHistoriographicalDesignation("mn", "Сюань Хань");
            RegisterHistoriographicalDesignation("th", "เสวียนฮั่น");
            RegisterHistoriographicalDesignation("vi", "Huyền Hán");
            RegisterHistoriographicalDesignation("ja", "玄漢");
            RegisterHistoriographicalDesignation("ru", "Сюань Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.GengshiHan;

        /// <inheritdoc />
        public override ReignTitleInfo<XuanhanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "更始" or "gengshi" => XuanhanReignTitles.Gengshi,
                _ => throw CreateOutOfReignTitleException<XuanhanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<XuanhanReignTitles>? CreateReignTitle(XuanhanReignTitles key)
        {
            return key switch
            {
                XuanhanReignTitles.Gengshi => new(key, "更始", 23, 25),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for Eastern Han (东汉), a Chinese dynasty.
    /// </summary>
    public class EasternHanInfo : BaseChineseDynastyInfo<EasternHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EasternHanInfo"/> class.
        /// </summary>
        internal EasternHanInfo()
            : base("东汉", "Eastern Han", "汉", 25, 220, [ImperialChinaPeriods.Han])
        {
            RegisterHistoriographicalDesignation("ko", "후한");
            RegisterHistoriographicalDesignation("mn", "Зүүн Хань");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ฮั่นตะวันออก");
            RegisterHistoriographicalDesignation("vi", "Đông Hán");
            RegisterHistoriographicalDesignation("ja", "後漢");
            RegisterHistoriographicalDesignation("ru", "Восточная Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.EasternHan;

        /// <inheritdoc />
        public override ReignTitleInfo<EasternHanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建武" or "jianwu" => EasternHanReignTitles.Jianwu,
                "建武中元" or "jianwuzhongyuan" => EasternHanReignTitles.JianwuZhongyuan,
                "永平" or "yongping" => EasternHanReignTitles.Yongping,
                "建初" or "jianchu" => EasternHanReignTitles.Jianchu,
                "元和" or "yuanhe" => EasternHanReignTitles.Yuanhe,
                "章和" or "zhanghe" => EasternHanReignTitles.Zhanghe,
                "永元" or "yongyuan" => EasternHanReignTitles.Yongyuan,
                "元兴" or "yuanxing" => EasternHanReignTitles.Yuanxing,
                "延平" or "yanping" => EasternHanReignTitles.Yanping,
                "永初" or "yongchu" => EasternHanReignTitles.Yongchu,
                "元初" or "yuanchu" => EasternHanReignTitles.Yuanchu,
                "永宁" or "yongning" => EasternHanReignTitles.Yongning,
                "建光" or "jianguang" => EasternHanReignTitles.Jianguang,
                "延光" or "yanguang" => EasternHanReignTitles.Yanguang,
                "永建" or "yongjian" => EasternHanReignTitles.Yongjian,
                "阳嘉" or "yangjia" => EasternHanReignTitles.Yangjia,
                "永和" or "yonghe" => EasternHanReignTitles.Yonghe,
                "汉安" or "hanan" => EasternHanReignTitles.Hanan,
                "建康" or "jiankang" => EasternHanReignTitles.Jiankang,
                "永嘉" or "yongjia" => EasternHanReignTitles.Yongjia,
                "本初" or "benchu" => EasternHanReignTitles.Benchu,
                "建和" or "jianhe" => EasternHanReignTitles.Jianhe,
                "和平" or "heping" => EasternHanReignTitles.Heping,
                "元嘉" or "yuanjia" => EasternHanReignTitles.Yuanjia,
                "永兴" or "yongxing" => EasternHanReignTitles.Yongxing,
                "永寿" or "yongshou" => EasternHanReignTitles.Yongshou,
                "延熹" or "yanxi" => EasternHanReignTitles.Yanxi,
                "永康" or "yongkang" => EasternHanReignTitles.Yongkang,
                "建宁" or "jianning" => EasternHanReignTitles.Jianning,
                "熹平" or "xiping" => EasternHanReignTitles.Xiping,
                "光和" or "guanghe" => EasternHanReignTitles.Guanghe,
                "中平" or "zhongping" => EasternHanReignTitles.Zhongping,
                "光熹" or "guangxi" => EasternHanReignTitles.Guangxi,
                "昭宁" or "zhaoning" => EasternHanReignTitles.Zhaoning,
                "永汉" or "yonghan" => EasternHanReignTitles.Yonghan,
                "初平" or "chuping" => EasternHanReignTitles.Chuping,
                "兴平" or "xingping" => EasternHanReignTitles.Xingping,
                "建安" or "jianan" => EasternHanReignTitles.Jianan,
                "延康" or "yankang" => EasternHanReignTitles.Yankang,
                _ => throw CreateOutOfReignTitleException<EasternHanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<EasternHanReignTitles>? CreateReignTitle(EasternHanReignTitles key)
        {
            return key switch
            {
                EasternHanReignTitles.Jianwu => new(key, "建武", 25, 56),
                EasternHanReignTitles.JianwuZhongyuan => new(key, "建武中元", 56, 57),
                EasternHanReignTitles.Yongping => new(key, "永平", 58, 75),
                EasternHanReignTitles.Jianchu => new(key, "建初", 76, 84),
                EasternHanReignTitles.Yuanhe => new(key, "元和", 84, 87),
                EasternHanReignTitles.Zhanghe => new(key, "章和", 87, 88),
                EasternHanReignTitles.Yongyuan => new(key, "永元", 89, 105),
                EasternHanReignTitles.Yuanxing => new(key, "元兴", 105, 105),
                EasternHanReignTitles.Yanping => new(key, "延平", 106, 106),
                EasternHanReignTitles.Yongchu => new(key, "永初", 107, 113),
                EasternHanReignTitles.Yuanchu => new(key, "元初", 114, 120),
                EasternHanReignTitles.Yongning => new(key, "永宁", 120, 121),
                EasternHanReignTitles.Jianguang => new(key, "建光", 121, 122),
                EasternHanReignTitles.Yanguang => new(key, "延光", 122, 125),
                EasternHanReignTitles.Yongjian => new(key, "永建", 126, 132),
                EasternHanReignTitles.Yangjia => new(key, "阳嘉", 132, 135),
                EasternHanReignTitles.Yonghe => new(key, "永和", 136, 141),
                EasternHanReignTitles.Hanan => new(key, "汉安", 142, 144),
                EasternHanReignTitles.Jiankang => new(key, "建康", 144, 144),
                EasternHanReignTitles.Yongjia => new(key, "永嘉", 145, 145),
                EasternHanReignTitles.Benchu => new(key, "本初", 146, 146),
                EasternHanReignTitles.Jianhe => new(key, "建和", 147, 149),
                EasternHanReignTitles.Heping => new(key, "和平", 150, 150),
                EasternHanReignTitles.Yuanjia => new(key, "元嘉", 151, 152),
                EasternHanReignTitles.Yongxing => new(key, "永兴", 153, 154),
                EasternHanReignTitles.Yongshou => new(key, "永寿", 155, 158),
                EasternHanReignTitles.Yanxi => new(key, "延熹", 158, 167),
                EasternHanReignTitles.Yongkang => new(key, "永康", 167, 167),
                EasternHanReignTitles.Jianning => new(key, "建宁", 168, 172),
                EasternHanReignTitles.Xiping => new(key, "熹平", 172, 178),
                EasternHanReignTitles.Guanghe => new(key, "光和", 178, 184),
                EasternHanReignTitles.Zhongping => new(key, "中平", 184, 189),
                EasternHanReignTitles.Guangxi => new(key, "光熹", 189, 189),
                EasternHanReignTitles.Zhaoning => new(key, "昭宁", 189, 189),
                EasternHanReignTitles.Yonghan => new(key, "永汉", 189, 189),
                EasternHanReignTitles.Chuping => new(key, "初平", 190, 193),
                EasternHanReignTitles.Xingping => new(key, "兴平", 194, 195),
                EasternHanReignTitles.Jianan => new(key, "建安", 196, 220),
                EasternHanReignTitles.Yankang => new(key, "延康", 220, 220),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 曹魏.
    /// </summary>
    public class CaoWeiInfo : BaseChineseDynastyInfo<CaoWeiReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CaoWeiInfo"/> class.
        /// </summary>
        internal CaoWeiInfo()
            : base("曹魏", "Cao Wei", "魏", 220, 265, [ImperialChinaPeriods.ThreeKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "조위");
            RegisterHistoriographicalDesignation("mn", "Цао Вэй");
            RegisterHistoriographicalDesignation("th", "วุยก๊ก");
            RegisterHistoriographicalDesignation("vi", "Tào Ngụy");
            RegisterHistoriographicalDesignation("ja", "曹魏");
            RegisterHistoriographicalDesignation("ru", "Цао Вэй");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.CaoWei;

        /// <inheritdoc />
        public override ReignTitleInfo<CaoWeiReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "黄初" or "huangchu" => CaoWeiReignTitles.Huangchu,
                "太和" or "taihe" => CaoWeiReignTitles.Taihe,
                "青龙" or "qinglong" => CaoWeiReignTitles.Qinglong,
                "景初" or "jingchu" => CaoWeiReignTitles.Jingchu,
                "正始" or "zhengshi" => CaoWeiReignTitles.Zhengshi,
                "嘉平" or "jiaping" => CaoWeiReignTitles.Jiaping,
                "正元" or "zhengyuan" => CaoWeiReignTitles.Zhengyuan,
                "甘露" or "ganlu" => CaoWeiReignTitles.Ganlu,
                "景元" or "jingyuan" => CaoWeiReignTitles.Jingyuan,
                "咸熙" or "xianxi" => CaoWeiReignTitles.Xianxi,
                _ => throw CreateOutOfReignTitleException<CaoWeiReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<CaoWeiReignTitles>? CreateReignTitle(CaoWeiReignTitles key)
        {
            return key switch
            {
                CaoWeiReignTitles.Huangchu => new(key, "黄初", 220, 226),
                CaoWeiReignTitles.Taihe => new(key, "太和", 227, 233),
                CaoWeiReignTitles.Qinglong => new(key, "青龙", 233, 237),
                CaoWeiReignTitles.Jingchu => new(key, "景初", 237, 239),
                CaoWeiReignTitles.Zhengshi => new(key, "正始", 240, 249),
                CaoWeiReignTitles.Jiaping => new(key, "嘉平", 249, 254),
                CaoWeiReignTitles.Zhengyuan => new(key, "正元", 254, 256),
                CaoWeiReignTitles.Ganlu => new(key, "甘露", 256, 260),
                CaoWeiReignTitles.Jingyuan => new(key, "景元", 260, 264),
                CaoWeiReignTitles.Xianxi => new(key, "咸熙", 264, 265),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 蜀汉.
    /// </summary>
    public class ShuHanInfo : BaseChineseDynastyInfo<ShuHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ShuHanInfo"/> class.
        /// </summary>
        internal ShuHanInfo()
            : base("蜀汉", "Shu Han", "汉", 221, 263, [ImperialChinaPeriods.ThreeKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "촉한");
            RegisterHistoriographicalDesignation("mn", "Шу Хань");
            RegisterHistoriographicalDesignation("th", "จ๊กก๊ก");
            RegisterHistoriographicalDesignation("vi", "Thục Hán");
            RegisterHistoriographicalDesignation("ja", "蜀漢");
            RegisterHistoriographicalDesignation("ru", "Шу Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.ShuHan;

        /// <inheritdoc />
        public override ReignTitleInfo<ShuHanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "章武" or "zhangwu" => ShuHanReignTitles.Zhangwu,
                "建兴" or "jianxing" => ShuHanReignTitles.Jianxing,
                "延熙" or "yanxi" => ShuHanReignTitles.Yanxi,
                "景耀" or "jingyao" => ShuHanReignTitles.Jingyao,
                "炎兴" or "yanxing" => ShuHanReignTitles.Yanxing,
                _ => throw CreateOutOfReignTitleException<ShuHanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<ShuHanReignTitles>? CreateReignTitle(ShuHanReignTitles key)
        {
            return key switch
            {
                ShuHanReignTitles.Zhangwu => new(key, "章武", 221, 223),
                ShuHanReignTitles.Jianxing => new(key, "建兴", 223, 237),
                ShuHanReignTitles.Yanxi => new(key, "延熙", 238, 257),
                ShuHanReignTitles.Jingyao => new(key, "景耀", 258, 263),
                ShuHanReignTitles.Yanxing => new(key, "炎兴", 263, 263),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 东吴.
    /// </summary>
    public class EasternWuInfo : BaseChineseDynastyInfo<EasternWuReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EasternWuInfo"/> class.
        /// </summary>
        internal EasternWuInfo()
            : base("东吴", "Eastern Wu", "吴", 222, 280, [ImperialChinaPeriods.ThreeKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "동오");
            RegisterHistoriographicalDesignation("mn", "Зүүн У");
            RegisterHistoriographicalDesignation("th", "ง่อก๊ก");
            RegisterHistoriographicalDesignation("vi", "Đông Ngô");
            RegisterHistoriographicalDesignation("ja", "東呉");
            RegisterHistoriographicalDesignation("ru", "Восточное У");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.EasternWu;

        /// <inheritdoc />
        public override ReignTitleInfo<EasternWuReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "黄武" or "huangwu" => EasternWuReignTitles.Huangwu,
                "黄龙" or "huanglong" => EasternWuReignTitles.Huanglong,
                "嘉禾" or "jiahe" => EasternWuReignTitles.Jiahe,
                "赤乌" or "chiwu" => EasternWuReignTitles.Chiwu,
                "太元" or "taiyuan" => EasternWuReignTitles.Taiyuan,
                "神凤" or "shenfeng" => EasternWuReignTitles.Shenfeng,
                "建兴" or "jianxing" => EasternWuReignTitles.Jianxing,
                "五凤" or "wufeng" => EasternWuReignTitles.Wufeng,
                "太平" or "taiping" => EasternWuReignTitles.Taiping,
                "永安" or "yongan" => EasternWuReignTitles.Yongan,
                "元兴" or "yuanxing" => EasternWuReignTitles.Yuanxing,
                "甘露" or "ganlu" => EasternWuReignTitles.Ganlu,
                "宝鼎" or "baoding" => EasternWuReignTitles.Baoding,
                "建衡" or "jianheng" => EasternWuReignTitles.Jianheng,
                "凤凰" or "fenghuang" => EasternWuReignTitles.Fenghuang,
                "天册" or "tiance" => EasternWuReignTitles.Tiance,
                "天玺" or "tianxi" => EasternWuReignTitles.Tianxi,
                "天纪" or "tianji" => EasternWuReignTitles.Tianji,
                _ => throw CreateOutOfReignTitleException<EasternWuReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<EasternWuReignTitles>? CreateReignTitle(EasternWuReignTitles key)
        {
            return key switch
            {
                EasternWuReignTitles.Huangwu => new(key, "黄武", 222, 229),
                EasternWuReignTitles.Huanglong => new(key, "黄龙", 229, 231),
                EasternWuReignTitles.Jiahe => new(key, "嘉禾", 232, 238),
                EasternWuReignTitles.Chiwu => new(key, "赤乌", 238, 251),
                EasternWuReignTitles.Taiyuan => new(key, "太元", 251, 252),
                EasternWuReignTitles.Shenfeng => new(key, "神凤", 252, 252),
                EasternWuReignTitles.Jianxing => new(key, "建兴", 252, 253),
                EasternWuReignTitles.Wufeng => new(key, "五凤", 254, 256),
                EasternWuReignTitles.Taiping => new(key, "太平", 256, 258),
                EasternWuReignTitles.Yongan => new(key, "永安", 258, 264),
                EasternWuReignTitles.Yuanxing => new(key, "元兴", 264, 265),
                EasternWuReignTitles.Ganlu => new(key, "甘露", 265, 265),
                EasternWuReignTitles.Baoding => new(key, "宝鼎", 266, 269),
                EasternWuReignTitles.Jianheng => new(key, "建衡", 269, 271),
                EasternWuReignTitles.Fenghuang => new(key, "凤凰", 272, 274),
                EasternWuReignTitles.Tiance => new(key, "天册", 275, 275),
                EasternWuReignTitles.Tianxi => new(key, "天玺", 276, 276),
                EasternWuReignTitles.Tianji => new(key, "天纪", 277, 280),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 西晋.
    /// </summary>
    public class WesternJinInfo : BaseChineseDynastyInfo<WesternJinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternJinInfo"/> class.
        /// </summary>
        internal WesternJinInfo()
            : base("西晋", "Western Jin", "晋", 265, 316, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "서진");
            RegisterHistoriographicalDesignation("mn", "Баруун Жинь");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์จิ้นตะวันตก");
            RegisterHistoriographicalDesignation("vi", "Tây Tấn");
            RegisterHistoriographicalDesignation("ja", "西晋");
            RegisterHistoriographicalDesignation("ru", "Западная Цзинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WesternJin;

        /// <inheritdoc />
        public override ReignTitleInfo<WesternJinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "泰始" or "taishi" => WesternJinReignTitles.Taishi,
                "咸宁" or "xianning" => WesternJinReignTitles.Xianning,
                "太康" or "taikang" => WesternJinReignTitles.Taikang,
                "太熙" or "taixi" => WesternJinReignTitles.Taixi,
                "永熙" or "yongxi" => WesternJinReignTitles.Yongxi,
                "永平" or "yongping" => WesternJinReignTitles.Yongping,
                "元康" or "yuankang" => WesternJinReignTitles.Yuankang,
                "永康" or "yongkang" => WesternJinReignTitles.Yongkang,
                "永宁" or "yongning" => WesternJinReignTitles.Yongning,
                "太安" or "taian" => WesternJinReignTitles.Taian,
                "永安" or "yongan" => WesternJinReignTitles.Yongan,
                "建武" or "jianwu" => WesternJinReignTitles.Jianwu,
                "永兴" or "yongxing" => WesternJinReignTitles.Yongxing,
                "光熙" or "guangxi" => WesternJinReignTitles.Guangxi,
                "永嘉" or "yongjia" => WesternJinReignTitles.Yongjia,
                "建兴" or "jianxing" => WesternJinReignTitles.Jianxing,
                _ => throw CreateOutOfReignTitleException<WesternJinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WesternJinReignTitles>? CreateReignTitle(WesternJinReignTitles key)
        {
            return key switch
            {
                WesternJinReignTitles.Taishi => new(key, "泰始", 265, 274),
                WesternJinReignTitles.Xianning => new(key, "咸宁", 275, 280),
                WesternJinReignTitles.Taikang => new(key, "太康", 280, 289),
                WesternJinReignTitles.Taixi => new(key, "太熙", 290, 290),
                WesternJinReignTitles.Yongxi => new(key, "永熙", 290, 290),
                WesternJinReignTitles.Yongping => new(key, "永平", 291, 291),
                WesternJinReignTitles.Yuankang => new(key, "元康", 291, 299),
                WesternJinReignTitles.Yongkang => new(key, "永康", 300, 300),
                WesternJinReignTitles.Yongning => new(key, "永宁", 301, 301),
                WesternJinReignTitles.Taian => new(key, "太安", 302, 303),
                WesternJinReignTitles.Yongan => new(key, "永安", 304, 304),
                WesternJinReignTitles.Jianwu => new(key, "建武", 304, 307),
                WesternJinReignTitles.Yongxing => new(key, "永兴", 304, 306),
                WesternJinReignTitles.Guangxi => new(key, "光熙", 306, 306),
                WesternJinReignTitles.Yongjia => new(key, "永嘉", 307, 313),
                WesternJinReignTitles.Jianxing => new(key, "建兴", 313, 317),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 东晋.
    /// </summary>
    public class EasternJinInfo : BaseChineseDynastyInfo<EasternJinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EasternJinInfo"/> class.
        /// </summary>
        internal EasternJinInfo()
            : base("东晋", "Eastern Jin", "晋", 317, 420, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "동진");
            RegisterHistoriographicalDesignation("mn", "Зүүн Жинь");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์จิ้นตะวันออก");
            RegisterHistoriographicalDesignation("vi", "Đông Tấn");
            RegisterHistoriographicalDesignation("ja", "東晋");
            RegisterHistoriographicalDesignation("ru", "Восточная Цзинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.EasternJin;

        /// <inheritdoc />
        public override ReignTitleInfo<EasternJinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建武" or "jianwu" => EasternJinReignTitles.Jianwu,
                "大兴" or "daxing" => EasternJinReignTitles.Daxing,
                "永昌" or "yongchang" => EasternJinReignTitles.Yongchang,
                "太宁" or "taining" => EasternJinReignTitles.Taining,
                "咸和" or "xianhe" => EasternJinReignTitles.Xianhe,
                "咸康" or "xiankang" => EasternJinReignTitles.Xiankang,
                "建元" or "jianyuan" => EasternJinReignTitles.Jianyuan,
                "永和" or "yonghe" => EasternJinReignTitles.Yonghe,
                "升平" or "shengping" => EasternJinReignTitles.Shengping,
                "隆和" or "longhe" => EasternJinReignTitles.Longhe,
                "兴宁" or "xingning" => EasternJinReignTitles.Xingning,
                "太和" or "taihe" => EasternJinReignTitles.Taihe,
                "咸安" or "xianan" => EasternJinReignTitles.Xianan,
                "宁康" or "ningkang" => EasternJinReignTitles.Ningkang,
                "太元" or "taiyuan" => EasternJinReignTitles.Taiyuan,
                "隆安" or "longan" => EasternJinReignTitles.Longan,
                "元兴" or "yuanxing" => EasternJinReignTitles.Yuanxing,
                "义熙" or "yixi" => EasternJinReignTitles.Yixi,
                "元熙" or "yuanxi" => EasternJinReignTitles.Yuanxi,
                _ => throw CreateOutOfReignTitleException<EasternJinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<EasternJinReignTitles>? CreateReignTitle(EasternJinReignTitles key)
        {
            return key switch
            {
                EasternJinReignTitles.Jianwu => new(key, "建武", 317, 318),
                EasternJinReignTitles.Daxing => new(key, "大兴", 318, 321),
                EasternJinReignTitles.Yongchang => new(key, "永昌", 322, 322),
                EasternJinReignTitles.Taining => new(key, "太宁", 323, 326),
                EasternJinReignTitles.Xianhe => new(key, "咸和", 326, 334),
                EasternJinReignTitles.Xiankang => new(key, "咸康", 335, 342),
                EasternJinReignTitles.Jianyuan => new(key, "建元", 343, 344),
                EasternJinReignTitles.Yonghe => new(key, "永和", 345, 356),
                EasternJinReignTitles.Shengping => new(key, "升平", 357, 361),
                EasternJinReignTitles.Longhe => new(key, "隆和", 362, 363),
                EasternJinReignTitles.Xingning => new(key, "兴宁", 363, 365),
                EasternJinReignTitles.Taihe => new(key, "太和", 366, 371),
                EasternJinReignTitles.Xianan => new(key, "咸安", 371, 372),
                EasternJinReignTitles.Ningkang => new(key, "宁康", 373, 375),
                EasternJinReignTitles.Taiyuan => new(key, "太元", 376, 396),
                EasternJinReignTitles.Longan => new(key, "隆安", 397, 401),
                EasternJinReignTitles.Yuanxing => new(key, "元兴", 402, 404),
                EasternJinReignTitles.Yixi => new(key, "义熙", 405, 418),
                EasternJinReignTitles.Yuanxi => new(key, "元熙", 419, 420),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 前凉.
    /// </summary>
    public class FormerLiangInfo : BaseChineseDynastyInfo<FormerLiangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormerLiangInfo"/> class.
        /// </summary>
        internal FormerLiangInfo()
            : base("前凉", "Former Liang", "凉", 320, 376, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "전량");
            RegisterHistoriographicalDesignation("mn", "Түрүү Лян");
            RegisterHistoriographicalDesignation("th", "เฉียนเหลียง");
            RegisterHistoriographicalDesignation("vi", "Tiền Lương");
            RegisterHistoriographicalDesignation("ja", "前涼");
            RegisterHistoriographicalDesignation("ru", "Ранняя Лян");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.FormerLiang;

        /// <inheritdoc />
        public override ReignTitleInfo<FormerLiangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建兴" or "jianxing" => FormerLiangReignTitles.Jianxing,
                "和平" or "heping" => FormerLiangReignTitles.Heping,
                "升平" or "shengping" => FormerLiangReignTitles.Shengping,
                _ => throw CreateOutOfReignTitleException<FormerLiangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<FormerLiangReignTitles>? CreateReignTitle(FormerLiangReignTitles key)
        {
            return key switch
            {
                FormerLiangReignTitles.Jianxing => new(key, "建兴", 317, 353),
                FormerLiangReignTitles.Heping => new(key, "和平", 354, 355),
                FormerLiangReignTitles.Shengping => new(key, "升平", 361, 376),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后凉.
    /// </summary>
    public class LaterLiangInfo : BaseChineseDynastyInfo<LaterLiangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterLiangInfo"/> class.
        /// </summary>
        internal LaterLiangInfo()
            : base("后凉", "Later Liang", "凉", 386, 403, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "후량");
            RegisterHistoriographicalDesignation("mn", "Хожуу Лян");
            RegisterHistoriographicalDesignation("th", "โฮ่วเหลียง");
            RegisterHistoriographicalDesignation("vi", "Hậu Lương");
            RegisterHistoriographicalDesignation("ja", "後涼");
            RegisterHistoriographicalDesignation("ru", "Поздняя Лян");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterLiangOfSixteenKingdoms;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterLiangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "太安" or "taian" => LaterLiangReignTitles.Taian,
                "麟嘉" or "linjia" => LaterLiangReignTitles.Linjia,
                "龙飞" or "longfei" => LaterLiangReignTitles.Longfei,
                "神鼎" or "shending" => LaterLiangReignTitles.Shending,
                _ => throw CreateOutOfReignTitleException<LaterLiangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterLiangReignTitles>? CreateReignTitle(LaterLiangReignTitles key)
        {
            return key switch
            {
                LaterLiangReignTitles.Taian => new(key, "太安", 386, 389),
                LaterLiangReignTitles.Linjia => new(key, "麟嘉", 389, 396),
                LaterLiangReignTitles.Longfei => new(key, "龙飞", 396, 399),
                LaterLiangReignTitles.Shending => new(key, "神鼎", 401, 403),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 南凉.
    /// </summary>
    public class SouthernLiangInfo : BaseChineseDynastyInfo<SouthernLiangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernLiangInfo"/> class.
        /// </summary>
        internal SouthernLiangInfo()
            : base("南凉", "Southern Liang", "凉", 397, 414, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "남량");
            RegisterHistoriographicalDesignation("mn", "Өмнөд Лян");
            RegisterHistoriographicalDesignation("th", "หนันเหลียง");
            RegisterHistoriographicalDesignation("vi", "Nam Lương");
            RegisterHistoriographicalDesignation("ja", "南涼");
            RegisterHistoriographicalDesignation("ru", "Южная Лян");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.SouthernLiang;

        /// <inheritdoc />
        public override ReignTitleInfo<SouthernLiangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "太初" or "taichu" => SouthernLiangReignTitles.Taichu,
                "建和" or "jianhe" => SouthernLiangReignTitles.Jianhe,
                "弘昌" or "hongchang" => SouthernLiangReignTitles.Hongchang,
                "嘉平" or "jiaping" => SouthernLiangReignTitles.Jiaping,
                _ => throw CreateOutOfReignTitleException<SouthernLiangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SouthernLiangReignTitles>? CreateReignTitle(SouthernLiangReignTitles key)
        {
            return key switch
            {
                SouthernLiangReignTitles.Taichu => new(key, "太初", 397, 399),
                SouthernLiangReignTitles.Jianhe => new(key, "建和", 400, 401),
                SouthernLiangReignTitles.Hongchang => new(key, "弘昌", 402, 404),
                SouthernLiangReignTitles.Jiaping => new(key, "嘉平", 408, 414),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 西凉.
    /// </summary>
    public class WesternLiangInfo : BaseChineseDynastyInfo<WesternLiangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternLiangInfo"/> class.
        /// </summary>
        internal WesternLiangInfo()
            : base("西凉", "Western Liang", "凉", 400, 421, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "서량");
            RegisterHistoriographicalDesignation("mn", "Баруун Лян");
            RegisterHistoriographicalDesignation("th", "ซีเหลียง");
            RegisterHistoriographicalDesignation("vi", "Tây Lương");
            RegisterHistoriographicalDesignation("ja", "西涼");
            RegisterHistoriographicalDesignation("ru", "Западная Лян");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WesternLiang;

        /// <inheritdoc />
        public override ReignTitleInfo<WesternLiangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "庚子" or "gengzi" => WesternLiangReignTitles.Gengzi,
                "建初" or "jianchu" => WesternLiangReignTitles.Jianchu,
                "嘉兴" or "jiaxing" => WesternLiangReignTitles.Jiaxing,
                _ => throw CreateOutOfReignTitleException<WesternLiangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WesternLiangReignTitles>? CreateReignTitle(WesternLiangReignTitles key)
        {
            return key switch
            {
                WesternLiangReignTitles.Gengzi => new(key, "庚子", 400, 404),
                WesternLiangReignTitles.Jianchu => new(key, "建初", 405, 417),
                WesternLiangReignTitles.Jiaxing => new(key, "嘉兴", 417, 420),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北凉.
    /// </summary>
    public class NorthernLiangInfo : BaseChineseDynastyInfo<NorthernLiangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernLiangInfo"/> class.
        /// </summary>
        internal NorthernLiangInfo()
            : base("北凉", "Northern Liang", "凉", 397, 439, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "북량");
            RegisterHistoriographicalDesignation("mn", "Умард Лян");
            RegisterHistoriographicalDesignation("th", "เป่ยเหลียง");
            RegisterHistoriographicalDesignation("vi", "Bắc Lương");
            RegisterHistoriographicalDesignation("ja", "北涼");
            RegisterHistoriographicalDesignation("ru", "Северная Лян");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernLiang;

        /// <inheritdoc />
        public override ReignTitleInfo<NorthernLiangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "神玺" or "shenxi" => NorthernLiangReignTitles.Shenxi,
                "天玺" or "tianxi" => NorthernLiangReignTitles.Tianxi,
                "永安" or "yongan" => NorthernLiangReignTitles.Yongan,
                "玄始" or "xuanshi" => NorthernLiangReignTitles.Xuanshi,
                "承玄" or "chengxuan" => NorthernLiangReignTitles.Chengxuan,
                "义和" or "yihe" => NorthernLiangReignTitles.Yihe,
                "永和" or "yonghe" => NorthernLiangReignTitles.Yonghe,
                "承平" or "chengping" => NorthernLiangReignTitles.Chengping,
                _ => throw CreateOutOfReignTitleException<NorthernLiangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NorthernLiangReignTitles>? CreateReignTitle(NorthernLiangReignTitles key)
        {
            return key switch
            {
                NorthernLiangReignTitles.Shenxi => new(key, "神玺", 397, 399),
                NorthernLiangReignTitles.Tianxi => new(key, "天玺", 399, 401),
                NorthernLiangReignTitles.Yongan => new(key, "永安", 401, 412),
                NorthernLiangReignTitles.Xuanshi => new(key, "玄始", 412, 428),
                NorthernLiangReignTitles.Chengxuan => new(key, "承玄", 428, 430),
                NorthernLiangReignTitles.Yihe => new(key, "义和", 431, 433),
                NorthernLiangReignTitles.Yonghe => new(key, "永和", 433, 439),
                NorthernLiangReignTitles.Chengping => new(key, "承平", 443, 460),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 前燕.
    /// </summary>
    public class FormerYanInfo : BaseChineseDynastyInfo<FormerYanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormerYanInfo"/> class.
        /// </summary>
        internal FormerYanInfo()
            : base("前燕", "Former Yan", "燕", 337, 370, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "전연");
            RegisterHistoriographicalDesignation("mn", "Түрүү Янь");
            RegisterHistoriographicalDesignation("th", "เฉียนเอี้ยน");
            RegisterHistoriographicalDesignation("vi", "Tiền Yên");
            RegisterHistoriographicalDesignation("ja", "前燕");
            RegisterHistoriographicalDesignation("ru", "Ранняя Янь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.FormerYan;

        /// <inheritdoc />
        public override ReignTitleInfo<FormerYanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "元玺" or "yuanxi" => FormerYanReignTitles.Yuanxi,
                "光寿" or "guangshou" => FormerYanReignTitles.Guangshou,
                "建熙" or "jianxi" => FormerYanReignTitles.Jianxi,
                _ => throw CreateOutOfReignTitleException<FormerYanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<FormerYanReignTitles>? CreateReignTitle(FormerYanReignTitles key)
        {
            return key switch
            {
                FormerYanReignTitles.Yuanxi => new(key, "元玺", 352, 357),
                FormerYanReignTitles.Guangshou => new(key, "光寿", 357, 359),
                FormerYanReignTitles.Jianxi => new(key, "建熙", 360, 370),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后燕.
    /// </summary>
    public class LaterYanInfo : BaseChineseDynastyInfo<LaterYanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterYanInfo"/> class.
        /// </summary>
        internal LaterYanInfo()
            : base("后燕", "Later Yan", "燕", 384, 407, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "후연");
            RegisterHistoriographicalDesignation("mn", "Хожуу Янь");
            RegisterHistoriographicalDesignation("th", "โฮ่วเอี้ยน");
            RegisterHistoriographicalDesignation("vi", "Hậu Yên");
            RegisterHistoriographicalDesignation("ja", "後燕");
            RegisterHistoriographicalDesignation("ru", "Поздняя Янь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterYan;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterYanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "燕元" or "yanyuan" => LaterYanReignTitles.Yanyuan,
                "建兴" or "jianxing" => LaterYanReignTitles.Jianxing,
                "永康" or "yongkang" => LaterYanReignTitles.Yongkang,
                "建平" or "jianping" => LaterYanReignTitles.Jianping,
                "长乐" or "changle" => LaterYanReignTitles.Changle,
                "光始" or "guangshi" => LaterYanReignTitles.Guangshi,
                "建始" or "jianshi" => LaterYanReignTitles.Jianshi,
                _ => throw CreateOutOfReignTitleException<LaterYanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterYanReignTitles>? CreateReignTitle(LaterYanReignTitles key)
        {
            return key switch
            {
                LaterYanReignTitles.Yanyuan => new(key, "燕元", 384, 386),
                LaterYanReignTitles.Jianxing => new(key, "建兴", 386, 396),
                LaterYanReignTitles.Yongkang => new(key, "永康", 396, 398),
                LaterYanReignTitles.Jianping => new(key, "建平", 398, 398),
                LaterYanReignTitles.Changle => new(key, "长乐", 399, 401),
                LaterYanReignTitles.Guangshi => new(key, "光始", 401, 406),
                LaterYanReignTitles.Jianshi => new(key, "建始", 407, 407),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 南燕.
    /// </summary>
    public class SouthernYanInfo : BaseChineseDynastyInfo<SouthernYanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernYanInfo"/> class.
        /// </summary>
        internal SouthernYanInfo()
            : base("南燕", "Southern Yan", "燕", 398, 410, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "남연");
            RegisterHistoriographicalDesignation("mn", "Өмнөд Янь");
            RegisterHistoriographicalDesignation("th", "หนันเอี้ยน");
            RegisterHistoriographicalDesignation("vi", "Nam Yên");
            RegisterHistoriographicalDesignation("ja", "南燕");
            RegisterHistoriographicalDesignation("ru", "Южная Янь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.SouthernYan;

        /// <inheritdoc />
        public override ReignTitleInfo<SouthernYanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "燕平" or "yanping" => SouthernYanReignTitles.Yanping,
                "建平" or "jianping" => SouthernYanReignTitles.Jianping,
                "太上" or "taishang" => SouthernYanReignTitles.Taishang,
                _ => throw CreateOutOfReignTitleException<SouthernYanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SouthernYanReignTitles>? CreateReignTitle(SouthernYanReignTitles key)
        {
            return key switch
            {
                SouthernYanReignTitles.Yanping => new(key, "燕平", 398, 399),
                SouthernYanReignTitles.Jianping => new(key, "建平", 400, 404),
                SouthernYanReignTitles.Taishang => new(key, "太上", 405, 410),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北燕.
    /// </summary>
    public class NorthernYanInfo : BaseChineseDynastyInfo<NorthernYanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernYanInfo"/> class.
        /// </summary>
        internal NorthernYanInfo()
            : base("北燕", "Northern Yan", "燕", 407, 436, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "북연");
            RegisterHistoriographicalDesignation("mn", "Умард Янь");
            RegisterHistoriographicalDesignation("th", "เป่ยเอี้ยน");
            RegisterHistoriographicalDesignation("vi", "Bắc Yên");
            RegisterHistoriographicalDesignation("ja", "北燕");
            RegisterHistoriographicalDesignation("ru", "Северная Янь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernYan;

        /// <inheritdoc />
        public override ReignTitleInfo<NorthernYanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "正始" or "zhengshi" => NorthernYanReignTitles.Zhengshi,
                "太平" or "taiping" => NorthernYanReignTitles.Taiping,
                "太兴" or "taixing" => NorthernYanReignTitles.Taixing,
                _ => throw CreateOutOfReignTitleException<NorthernYanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NorthernYanReignTitles>? CreateReignTitle(NorthernYanReignTitles key)
        {
            return key switch
            {
                NorthernYanReignTitles.Zhengshi => new(key, "正始", 407, 409),
                NorthernYanReignTitles.Taiping => new(key, "太平", 409, 430),
                NorthernYanReignTitles.Taixing => new(key, "太兴", 431, 436),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 前秦.
    /// </summary>
    public class FormerQinInfo : BaseChineseDynastyInfo<FormerQinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormerQinInfo"/> class.
        /// </summary>
        internal FormerQinInfo()
            : base("前秦", "Former Qin", "秦", 351, 394, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "전진");
            RegisterHistoriographicalDesignation("mn", "Түрүү Цинь");
            RegisterHistoriographicalDesignation("th", "เฉียนฉิน");
            RegisterHistoriographicalDesignation("vi", "Tiền Tần");
            RegisterHistoriographicalDesignation("ja", "前秦");
            RegisterHistoriographicalDesignation("ru", "Ранняя Цинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.FormerQin;

        /// <inheritdoc />
        public override ReignTitleInfo<FormerQinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "皇始" or "huangshi" => FormerQinReignTitles.Huangshi,
                "寿光" or "shouguang" => FormerQinReignTitles.Shouguang,
                "永兴" or "yongxing" => FormerQinReignTitles.Yongxing,
                "甘露" or "ganlu" => FormerQinReignTitles.Ganlu,
                "建元" or "jianyuan" => FormerQinReignTitles.Jianyuan,
                "太安" or "taian" => FormerQinReignTitles.Taian,
                "太初" or "taichu" => FormerQinReignTitles.Taichu,
                "延初" or "yanchu" => FormerQinReignTitles.Yanchu,
                _ => throw CreateOutOfReignTitleException<FormerQinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<FormerQinReignTitles>? CreateReignTitle(FormerQinReignTitles key)
        {
            return key switch
            {
                FormerQinReignTitles.Huangshi => new(key, "皇始", 351, 355),
                FormerQinReignTitles.Shouguang => new(key, "寿光", 355, 357),
                FormerQinReignTitles.Yongxing => new(key, "永兴", 357, 359),
                FormerQinReignTitles.Ganlu => new(key, "甘露", 359, 364),
                FormerQinReignTitles.Jianyuan => new(key, "建元", 365, 385),
                FormerQinReignTitles.Taian => new(key, "太安", 385, 386),
                FormerQinReignTitles.Taichu => new(key, "太初", 386, 394),
                FormerQinReignTitles.Yanchu => new(key, "延初", 394, 394),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后秦.
    /// </summary>
    public class LaterQinInfo : BaseChineseDynastyInfo<LaterQinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterQinInfo"/> class.
        /// </summary>
        internal LaterQinInfo()
            : base("后秦", "Later Qin", "秦", 384, 417, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "후진");
            RegisterHistoriographicalDesignation("mn", "Хожуу Цинь");
            RegisterHistoriographicalDesignation("th", "โฮ่วฉิน");
            RegisterHistoriographicalDesignation("vi", "Hậu Tần");
            RegisterHistoriographicalDesignation("ja", "後秦");
            RegisterHistoriographicalDesignation("ru", "Поздняя Цинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterQin;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterQinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "白雀" or "baique" => LaterQinReignTitles.Baique,
                "建初" or "jianchu" => LaterQinReignTitles.Jianchu,
                "皇初" or "huangchu" => LaterQinReignTitles.Huangchu,
                "弘始" or "hongshi" => LaterQinReignTitles.Hongshi,
                "永和" or "yonghe" => LaterQinReignTitles.Yonghe,
                _ => throw CreateOutOfReignTitleException<LaterQinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterQinReignTitles>? CreateReignTitle(LaterQinReignTitles key)
        {
            return key switch
            {
                LaterQinReignTitles.Baique => new(key, "白雀", 384, 386),
                LaterQinReignTitles.Jianchu => new(key, "建初", 386, 394),
                LaterQinReignTitles.Huangchu => new(key, "皇初", 394, 399),
                LaterQinReignTitles.Hongshi => new(key, "弘始", 399, 416),
                LaterQinReignTitles.Yonghe => new(key, "永和", 416, 417),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 西秦.
    /// </summary>
    public class WesternQinInfo : BaseChineseDynastyInfo<WesternQinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternQinInfo"/> class.
        /// </summary>
        internal WesternQinInfo()
            : base("西秦", "Western Qin", "秦", 385, 431, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "서진");
            RegisterHistoriographicalDesignation("mn", "Баруун Цинь");
            RegisterHistoriographicalDesignation("th", "ซีฉิน");
            RegisterHistoriographicalDesignation("vi", "Tây Tần");
            RegisterHistoriographicalDesignation("ja", "西秦");
            RegisterHistoriographicalDesignation("ru", "Западная Цинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WesternQin;

        /// <inheritdoc />
        public override ReignTitleInfo<WesternQinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建义" or "jianyi" => WesternQinReignTitles.Jianyi,
                "太初" or "taichu" => WesternQinReignTitles.Taichu,
                "更始" or "gengshi" => WesternQinReignTitles.Gengshi,
                "永康" or "yongkang" => WesternQinReignTitles.Yongkang,
                "建弘" or "jianhong" => WesternQinReignTitles.Jianhong,
                "永弘" or "yonghong" => WesternQinReignTitles.Yonghong,
                _ => throw CreateOutOfReignTitleException<WesternQinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WesternQinReignTitles>? CreateReignTitle(WesternQinReignTitles key)
        {
            return key switch
            {
                WesternQinReignTitles.Jianyi => new(key, "建义", 385, 388),
                WesternQinReignTitles.Taichu => new(key, "太初", 388, 400),
                WesternQinReignTitles.Gengshi => new(key, "更始", 409, 412),
                WesternQinReignTitles.Yongkang => new(key, "永康", 412, 419),
                WesternQinReignTitles.Jianhong => new(key, "建弘", 420, 428),
                WesternQinReignTitles.Yonghong => new(key, "永弘", 428, 431),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 前赵.
    /// </summary>
    public class FormerZhaoInfo : BaseChineseDynastyInfo<FormerZhaoReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormerZhaoInfo"/> class.
        /// </summary>
        internal FormerZhaoInfo()
            : base("前赵", "Former Zhao", "赵", 304, 329, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "전조");
            RegisterHistoriographicalDesignation("mn", "Хань Жао");
            RegisterHistoriographicalDesignation("th", "ฮั่นเจ้า");
            RegisterHistoriographicalDesignation("vi", "Tiền Triệu");
            RegisterHistoriographicalDesignation("ja", "前趙");
            RegisterHistoriographicalDesignation("ru", "Ранняя Чжао");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.FormerZhao;

        /// <inheritdoc />
        public override ReignTitleInfo<FormerZhaoReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "元熙" or "yuanxi" => FormerZhaoReignTitles.Yuanxi,
                "永凤" or "yongfeng" => FormerZhaoReignTitles.Yongfeng,
                "河瑞" or "herui" => FormerZhaoReignTitles.Herui,
                "光兴" or "guangxing" => FormerZhaoReignTitles.Guangxing,
                "嘉平" or "jiaping" => FormerZhaoReignTitles.Jiaping,
                "建元" or "jianyuan" => FormerZhaoReignTitles.Jianyuan,
                "麟嘉" or "linjia" => FormerZhaoReignTitles.Linjia,
                "汉昌" or "hanchang" => FormerZhaoReignTitles.Hanchang,
                "光初" or "guangchu" => FormerZhaoReignTitles.Guangchu,
                _ => throw CreateOutOfReignTitleException<FormerZhaoReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<FormerZhaoReignTitles>? CreateReignTitle(FormerZhaoReignTitles key)
        {
            return key switch
            {
                FormerZhaoReignTitles.Yuanxi => new(key, "元熙", 304, 308),
                FormerZhaoReignTitles.Yongfeng => new(key, "永凤", 308, 309),
                FormerZhaoReignTitles.Herui => new(key, "河瑞", 309, 310),
                FormerZhaoReignTitles.Guangxing => new(key, "光兴", 310, 311),
                FormerZhaoReignTitles.Jiaping => new(key, "嘉平", 311, 315),
                FormerZhaoReignTitles.Jianyuan => new(key, "建元", 315, 316),
                FormerZhaoReignTitles.Linjia => new(key, "麟嘉", 316, 318),
                FormerZhaoReignTitles.Hanchang => new(key, "汉昌", 318, 318),
                FormerZhaoReignTitles.Guangchu => new(key, "光初", 318, 329),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后赵.
    /// </summary>
    public class LaterZhaoInfo : BaseChineseDynastyInfo<LaterZhaoReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterZhaoInfo"/> class.
        /// </summary>
        internal LaterZhaoInfo()
            : base("后赵", "Later Zhao", "赵", 319, 351, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "후조");
            RegisterHistoriographicalDesignation("mn", "Хожуу Жао");
            RegisterHistoriographicalDesignation("th", "สือเจ้า");
            RegisterHistoriographicalDesignation("vi", "Hậu Triệu");
            RegisterHistoriographicalDesignation("ja", "後趙");
            RegisterHistoriographicalDesignation("ru", "Поздняя Чжао");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterZhao;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterZhaoReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "太和" or "taihe" => LaterZhaoReignTitles.Taihe,
                "建平" or "jianping" => LaterZhaoReignTitles.Jianping,
                "延熙" or "yanxi" => LaterZhaoReignTitles.Yanxi,
                "建武" or "jianwu" => LaterZhaoReignTitles.Jianwu,
                "太宁" or "taining" => LaterZhaoReignTitles.Taining,
                "青龙" or "qinglong" => LaterZhaoReignTitles.Qinglong,
                "永宁" or "yongning" => LaterZhaoReignTitles.Yongning,
                _ => throw CreateOutOfReignTitleException<LaterZhaoReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterZhaoReignTitles>? CreateReignTitle(LaterZhaoReignTitles key)
        {
            return key switch
            {
                LaterZhaoReignTitles.Taihe => new(key, "太和", 328, 330),
                LaterZhaoReignTitles.Jianping => new(key, "建平", 330, 333),
                LaterZhaoReignTitles.Yanxi => new(key, "延熙", 334, 334),
                LaterZhaoReignTitles.Jianwu => new(key, "建武", 335, 348),
                LaterZhaoReignTitles.Taining => new(key, "太宁", 349, 349),
                LaterZhaoReignTitles.Qinglong => new(key, "青龙", 350, 350),
                LaterZhaoReignTitles.Yongning => new(key, "永宁", 350, 351),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 成汉.
    /// </summary>
    public class ChengHanInfo : BaseChineseDynastyInfo<ChengHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChengHanInfo"/> class.
        /// </summary>
        internal ChengHanInfo()
            : base("成汉", "Cheng Han", "汉", 304, 347, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "성한");
            RegisterHistoriographicalDesignation("mn", "Чэн Хань");
            RegisterHistoriographicalDesignation("th", "เฉิงฮั่น");
            RegisterHistoriographicalDesignation("vi", "Thành Hán");
            RegisterHistoriographicalDesignation("ja", "成漢");
            RegisterHistoriographicalDesignation("ru", "Чэн Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.ChengHan;

        /// <inheritdoc />
        public override ReignTitleInfo<ChengHanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建初" or "jianchu" => ChengHanReignTitles.Jianchu,
                "建兴" or "jianxing" => ChengHanReignTitles.Jianxing,
                "晏平" or "yanping" => ChengHanReignTitles.Yanping,
                "玉衡" => ChengHanReignTitles.Yuheng,
                "yuheng" or "玉恒" or "yuhengvariant" => ChengHanReignTitles.YuhengVariant,
                "汉兴" or "hanxing" => ChengHanReignTitles.Hanxing,
                "太和" or "taihe" => ChengHanReignTitles.Taihe,
                "嘉宁" or "jianing" => ChengHanReignTitles.Jianing,
                _ => throw CreateOutOfReignTitleException<ChengHanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<ChengHanReignTitles>? CreateReignTitle(ChengHanReignTitles key)
        {
            return key switch
            {
                ChengHanReignTitles.Jianchu => new(key, "建初", 303, 304),
                ChengHanReignTitles.Jianxing => new(key, "建兴", 304, 306),
                ChengHanReignTitles.Yanping => new(key, "晏平", 306, 310),
                ChengHanReignTitles.Yuheng => new(key, "玉衡", 311, 334),
                ChengHanReignTitles.YuhengVariant => new(key, "玉恒", 335, 338),
                ChengHanReignTitles.Hanxing => new(key, "汉兴", 338, 343),
                ChengHanReignTitles.Taihe => new(key, "太和", 344, 346),
                ChengHanReignTitles.Jianing => new(key, "嘉宁", 346, 347),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 胡夏.
    /// </summary>
    public class XiaOfSixteenKingdomsInfo : BaseChineseDynastyInfo<XiaOfSixteenKingdomsReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XiaOfSixteenKingdomsInfo"/> class.
        /// </summary>
        internal XiaOfSixteenKingdomsInfo()
            : base("胡夏", "Helian Xia", "夏", 407, 431, [ImperialChinaPeriods.Jin])
        {
            RegisterHistoriographicalDesignation("ko", "호하");
            RegisterHistoriographicalDesignation("mn", "Хэлянь Ся");
            RegisterHistoriographicalDesignation("th", "หูเซี่ย");
            RegisterHistoriographicalDesignation("vi", "Hồ Hạ");
            RegisterHistoriographicalDesignation("ja", "胡夏");
            RegisterHistoriographicalDesignation("ru", "Ся Хэлянь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.HelianXia;

        /// <inheritdoc />
        public override ReignTitleInfo<XiaOfSixteenKingdomsReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "龙升" or "longsheng" => XiaOfSixteenKingdomsReignTitles.Longsheng,
                "凤翔" or "fengxiang" => XiaOfSixteenKingdomsReignTitles.Fengxiang,
                "昌武" or "changwu" => XiaOfSixteenKingdomsReignTitles.Changwu,
                "真兴" or "zhenxing" => XiaOfSixteenKingdomsReignTitles.Zhenxing,
                "承光" or "chengguang" => XiaOfSixteenKingdomsReignTitles.Chengguang,
                "胜光" or "shengguang" => XiaOfSixteenKingdomsReignTitles.Shengguang,
                _ => throw CreateOutOfReignTitleException<XiaOfSixteenKingdomsReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<XiaOfSixteenKingdomsReignTitles>? CreateReignTitle(XiaOfSixteenKingdomsReignTitles key)
        {
            return key switch
            {
                XiaOfSixteenKingdomsReignTitles.Longsheng => new(key, "龙升", 407, 413),
                XiaOfSixteenKingdomsReignTitles.Fengxiang => new(key, "凤翔", 413, 418),
                XiaOfSixteenKingdomsReignTitles.Changwu => new(key, "昌武", 418, 418),
                XiaOfSixteenKingdomsReignTitles.Zhenxing => new(key, "真兴", 419, 425),
                XiaOfSixteenKingdomsReignTitles.Chengguang => new(key, "承光", 425, 428),
                XiaOfSixteenKingdomsReignTitles.Shengguang => new(key, "胜光", 428, 431),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 刘宋.
    /// </summary>
    public class LiuSongInfo : BaseChineseDynastyInfo<LiuSongReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LiuSongInfo"/> class.
        /// </summary>
        internal LiuSongInfo()
            : base("刘宋", "Liu Song", "宋", 420, 479, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "유송");
            RegisterHistoriographicalDesignation("mn", "Лю Сүн");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์หลิวซ่ง");
            RegisterHistoriographicalDesignation("vi", "Lưu Tống");
            RegisterHistoriographicalDesignation("ja", "劉宋");
            RegisterHistoriographicalDesignation("ru", "Лю Сун");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LiuSong;

        /// <inheritdoc />
        public override ReignTitleInfo<LiuSongReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "永初" or "yongchu" => LiuSongReignTitles.Yongchu,
                "景平" or "jingping" => LiuSongReignTitles.Jingping,
                "元嘉" or "yuanjia" => LiuSongReignTitles.Yuanjia,
                "太初" or "taichu" or "taichuliushao" => LiuSongReignTitles.TaichuLiuShao,
                "孝建" or "xiaojian" => LiuSongReignTitles.Xiaojian,
                "大明" or "daming" => LiuSongReignTitles.Daming,
                "永光" or "yongguang" => LiuSongReignTitles.Yongguang,
                "景和" or "jinghe" => LiuSongReignTitles.Jinghe,
                "泰始" or "taishi" => LiuSongReignTitles.Taishi,
                "泰豫" or "taiyu" => LiuSongReignTitles.Taiyu,
                "元徽" or "yuanhui" => LiuSongReignTitles.Yuanhui,
                "昇明" or "shengming" => LiuSongReignTitles.Shengming,
                _ => throw CreateOutOfReignTitleException<LiuSongReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LiuSongReignTitles>? CreateReignTitle(LiuSongReignTitles key)
        {
            return key switch
            {
                LiuSongReignTitles.Yongchu => new(key, "永初", 420, 422),
                LiuSongReignTitles.Jingping => new(key, "景平", 423, 423),
                LiuSongReignTitles.Yuanjia => new(key, "元嘉", 424, 453),
                LiuSongReignTitles.TaichuLiuShao => new(key, "太初", 453, 453),
                LiuSongReignTitles.Xiaojian => new(key, "孝建", 454, 456),
                LiuSongReignTitles.Daming => new(key, "大明", 457, 464),
                LiuSongReignTitles.Yongguang => new(key, "永光", 465, 465),
                LiuSongReignTitles.Jinghe => new(key, "景和", 465, 465),
                LiuSongReignTitles.Taishi => new(key, "泰始", 465, 471),
                LiuSongReignTitles.Taiyu => new(key, "泰豫", 472, 472),
                LiuSongReignTitles.Yuanhui => new(key, "元徽", 473, 477),
                LiuSongReignTitles.Shengming => new(key, "昇明", 477, 479),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 南齐.
    /// </summary>
    public class SouthernQiInfo : BaseChineseDynastyInfo<SouthernQiReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernQiInfo"/> class.
        /// </summary>
        internal SouthernQiInfo()
            : base("南齐", "Southern Qi", "齐", 479, 502, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "남제");
            RegisterHistoriographicalDesignation("mn", "Өмнөд Ци");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ฉีใต้");
            RegisterHistoriographicalDesignation("vi", "Nam Tề");
            RegisterHistoriographicalDesignation("ja", "南斉");
            RegisterHistoriographicalDesignation("ru", "Южная Ци");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.SouthernQi;

        /// <inheritdoc />
        public override ReignTitleInfo<SouthernQiReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建元" or "jianyuan" => SouthernQiReignTitles.Jianyuan,
                "永明" or "yongming" => SouthernQiReignTitles.Yongming,
                "隆昌" or "longchang" => SouthernQiReignTitles.Longchang,
                "延兴" or "yanxing" => SouthernQiReignTitles.Yanxing,
                "建武" or "jianwu" => SouthernQiReignTitles.Jianwu,
                "永泰" or "yongtai" => SouthernQiReignTitles.Yongtai,
                "永元" or "yongyuan" => SouthernQiReignTitles.Yongyuan,
                "中兴" or "zhongxing" => SouthernQiReignTitles.Zhongxing,
                _ => throw CreateOutOfReignTitleException<SouthernQiReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SouthernQiReignTitles>? CreateReignTitle(SouthernQiReignTitles key)
        {
            return key switch
            {
                SouthernQiReignTitles.Jianyuan => new(key, "建元", 479, 482),
                SouthernQiReignTitles.Yongming => new(key, "永明", 483, 493),
                SouthernQiReignTitles.Longchang => new(key, "隆昌", 494, 494),
                SouthernQiReignTitles.Yanxing => new(key, "延兴", 494, 494),
                SouthernQiReignTitles.Jianwu => new(key, "建武", 494, 498),
                SouthernQiReignTitles.Yongtai => new(key, "永泰", 498, 498),
                SouthernQiReignTitles.Yongyuan => new(key, "永元", 499, 501),
                SouthernQiReignTitles.Zhongxing => new(key, "中兴", 501, 502),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 梁.
    /// </summary>
    public class LiangInfo : BaseChineseDynastyInfo<LiangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LiangInfo"/> class.
        /// </summary>
        internal LiangInfo()
            : base("梁", "Liang", "梁", 502, 557, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "양나라");
            RegisterHistoriographicalDesignation("mn", "Лян улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เหลียง");
            RegisterHistoriographicalDesignation("vi", "Nhà Lương");
            RegisterHistoriographicalDesignation("ja", "梁");
            RegisterHistoriographicalDesignation("ru", "Лян");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Liang;

        /// <inheritdoc />
        public override ReignTitleInfo<LiangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天监" or "tianjian" => LiangReignTitles.Tianjian,
                "普通" or "putong" => LiangReignTitles.Putong,
                "大通" => LiangReignTitles.Datong,
                "datong" or "大同" or "datong2" => LiangReignTitles.Datong2,
                "中大通" => LiangReignTitles.Zhongdatong,
                "zhongdatong" or "中大同" or "zhongdatong2" => LiangReignTitles.Zhongdatong2,
                "太清" or "taiqing" => LiangReignTitles.Taiqing,
                "大宝" or "dabao" => LiangReignTitles.Dabao,
                "天正" or "tianzheng" => LiangReignTitles.Tianzheng,
                "承圣" or "chengsheng" => LiangReignTitles.Chengsheng,
                "天成" or "tiancheng" => LiangReignTitles.Tiancheng,
                "绍泰" or "shaotai" => LiangReignTitles.Shaotai,
                "太平" or "taiping" => LiangReignTitles.Taiping,
                "天启" or "tianqi" => LiangReignTitles.Tianqi,
                _ => throw CreateOutOfReignTitleException<LiangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LiangReignTitles>? CreateReignTitle(LiangReignTitles key)
        {
            return key switch
            {
                LiangReignTitles.Tianjian => new(key, "天监", 502, 519),
                LiangReignTitles.Putong => new(key, "普通", 520, 527),
                LiangReignTitles.Datong => new(key, "大通", 527, 529),
                LiangReignTitles.Zhongdatong => new(key, "中大通", 529, 534),
                LiangReignTitles.Datong2 => new(key, "大同", 535, 546),
                LiangReignTitles.Zhongdatong2 => new(key, "中大同", 546, 547),
                LiangReignTitles.Taiqing => new(key, "太清", 547, 549),
                LiangReignTitles.Dabao => new(key, "大宝", 550, 551),
                LiangReignTitles.Tianzheng => new(key, "天正", 552, 553),
                LiangReignTitles.Chengsheng => new(key, "承圣", 552, 555),
                LiangReignTitles.Tiancheng => new(key, "天成", 555, 555),
                LiangReignTitles.Shaotai => new(key, "绍泰", 555, 556),
                LiangReignTitles.Taiping => new(key, "太平", 556, 557),
                LiangReignTitles.Tianqi => new(key, "天启", 558, 560),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 陈.
    /// </summary>
    public class ChenInfo : BaseChineseDynastyInfo<ChenReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChenInfo"/> class.
        /// </summary>
        internal ChenInfo()
            : base("陈", "Chen", "陈", 557, 589, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "진나라");
            RegisterHistoriographicalDesignation("mn", "Чэнь улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เฉิน");
            RegisterHistoriographicalDesignation("vi", "Nhà Trần");
            RegisterHistoriographicalDesignation("ja", "陳");
            RegisterHistoriographicalDesignation("ru", "Чэнь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Chen;

        /// <inheritdoc />
        public override ReignTitleInfo<ChenReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "永定" or "yongding" => ChenReignTitles.Yongding,
                "天嘉" or "tianjia" => ChenReignTitles.Tianjia,
                "天康" or "tiankang" => ChenReignTitles.Tiankang,
                "光大" or "guangda" => ChenReignTitles.Guangda,
                "太建" or "taijian" => ChenReignTitles.Taijian,
                "至德" or "zhide" => ChenReignTitles.Zhide,
                "祯明" or "zhenming" => ChenReignTitles.Zhenming,
                _ => throw CreateOutOfReignTitleException<ChenReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<ChenReignTitles>? CreateReignTitle(ChenReignTitles key)
        {
            return key switch
            {
                ChenReignTitles.Yongding => new(key, "永定", 557, 559),
                ChenReignTitles.Tianjia => new(key, "天嘉", 560, 566),
                ChenReignTitles.Tiankang => new(key, "天康", 566, 566),
                ChenReignTitles.Guangda => new(key, "光大", 567, 568),
                ChenReignTitles.Taijian => new(key, "太建", 569, 582),
                ChenReignTitles.Zhide => new(key, "至德", 583, 586),
                ChenReignTitles.Zhenming => new(key, "祯明", 587, 589),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北魏.
    /// </summary>
    public class NorthernWeiInfo : BaseChineseDynastyInfo<NorthernWeiReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernWeiInfo"/> class.
        /// </summary>
        internal NorthernWeiInfo()
            : base("北魏", "Northern Wei", "魏", 386, 534, [ImperialChinaPeriods.Jin, ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "북위");
            RegisterHistoriographicalDesignation("mn", "Умард Вэй");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เว่ย์เหนือ");
            RegisterHistoriographicalDesignation("vi", "Bắc Ngụy");
            RegisterHistoriographicalDesignation("ja", "北魏");
            RegisterHistoriographicalDesignation("ru", "Северная Вэй");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernWei;

        /// <inheritdoc />
        public override ReignTitleInfo<NorthernWeiReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "登国" or "dengguo" => NorthernWeiReignTitles.Dengguo,
                "皇始" or "huangshi" => NorthernWeiReignTitles.Huangshi,
                "天兴" or "tianxing" => NorthernWeiReignTitles.Tianxing,
                "天赐" or "tianci" => NorthernWeiReignTitles.Tianci,
                "永兴" or "yongxing" or "yongxingafterzhongxing" => NorthernWeiReignTitles.YongxingAfterZhongxing,
                "神瑞" or "shenrui" => NorthernWeiReignTitles.Shenrui,
                "泰常" or "taichang" => NorthernWeiReignTitles.Taichang,
                "始光" or "shiguang" => NorthernWeiReignTitles.Shiguang,
                "神䴥" or "shenjia" => NorthernWeiReignTitles.Shenjia,
                "延和" or "yanhe" => NorthernWeiReignTitles.Yanhe,
                "太延" or "taiyan" => NorthernWeiReignTitles.Taiyan,
                "太平真君" or "taipingzhenjun" => NorthernWeiReignTitles.TaipingZhenjun,
                "正平" or "zhengping" => NorthernWeiReignTitles.Zhengping,
                "承平" or "chengping" => NorthernWeiReignTitles.Chengping,
                "兴安" or "xingan" => NorthernWeiReignTitles.Xingan,
                "兴光" or "xingguang" => NorthernWeiReignTitles.Xingguang,
                "太安" or "taian" => NorthernWeiReignTitles.Taian,
                "和平" or "heping" => NorthernWeiReignTitles.Heping,
                "天安" or "tianan" => NorthernWeiReignTitles.Tianan,
                "皇兴" or "huangxing" => NorthernWeiReignTitles.Huangxing,
                "延兴" or "yanxing" => NorthernWeiReignTitles.Yanxing,
                "承明" or "chengming" => NorthernWeiReignTitles.Chengming,
                "太和" or "taihe" => NorthernWeiReignTitles.Taihe,
                "景明" or "jingming" => NorthernWeiReignTitles.Jingming,
                "正始" or "zhengshi" => NorthernWeiReignTitles.Zhengshi,
                "永平" or "yongping" => NorthernWeiReignTitles.Yongping,
                "延昌" or "yanchang" => NorthernWeiReignTitles.Yanchang,
                "熙平" or "xiping" => NorthernWeiReignTitles.Xiping,
                "神龟" or "shengui" => NorthernWeiReignTitles.Shengui,
                "正光" or "zhengguang" => NorthernWeiReignTitles.Zhengguang,
                "孝昌" or "xiaochang" => NorthernWeiReignTitles.Xiaochang,
                "武泰" or "wutai" => NorthernWeiReignTitles.Wutai,
                "建义" or "jianyi" => NorthernWeiReignTitles.Jianyi,
                "永安" or "yongan" => NorthernWeiReignTitles.Yongan,
                "建明" or "jianming" => NorthernWeiReignTitles.Jianming,
                "普泰" or "putai" => NorthernWeiReignTitles.Putai,
                "中兴" or "zhongxing" => NorthernWeiReignTitles.Zhongxing,
                "永熙" or "yongxi" => NorthernWeiReignTitles.Yongxi,
                _ => throw CreateOutOfReignTitleException<NorthernWeiReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NorthernWeiReignTitles>? CreateReignTitle(NorthernWeiReignTitles key)
        {
            return key switch
            {
                NorthernWeiReignTitles.Dengguo => new(key, "登国", 386, 396),
                NorthernWeiReignTitles.Huangshi => new(key, "皇始", 396, 398),
                NorthernWeiReignTitles.Tianxing => new(key, "天兴", 398, 404),
                NorthernWeiReignTitles.Tianci => new(key, "天赐", 404, 409),
                NorthernWeiReignTitles.Yongxing => new(key, "永兴", 409, 413),
                NorthernWeiReignTitles.Shenrui => new(key, "神瑞", 414, 415),
                NorthernWeiReignTitles.Taichang => new(key, "泰常", 416, 423),
                NorthernWeiReignTitles.Shiguang => new(key, "始光", 424, 428),
                NorthernWeiReignTitles.Shenjia => new(key, "神䴥", 428, 431),
                NorthernWeiReignTitles.Yanhe => new(key, "延和", 432, 434),
                NorthernWeiReignTitles.Taiyan => new(key, "太延", 435, 440),
                NorthernWeiReignTitles.TaipingZhenjun => new(key, "太平真君", 440, 451),
                NorthernWeiReignTitles.Zhengping => new(key, "正平", 451, 452),
                NorthernWeiReignTitles.Chengping => new(key, "承平", 452, 452),
                NorthernWeiReignTitles.Xingan => new(key, "兴安", 452, 454),
                NorthernWeiReignTitles.Xingguang => new(key, "兴光", 454, 455),
                NorthernWeiReignTitles.Taian => new(key, "太安", 455, 459),
                NorthernWeiReignTitles.Heping => new(key, "和平", 460, 465),
                NorthernWeiReignTitles.Tianan => new(key, "天安", 466, 467),
                NorthernWeiReignTitles.Huangxing => new(key, "皇兴", 467, 471),
                NorthernWeiReignTitles.Yanxing => new(key, "延兴", 471, 476),
                NorthernWeiReignTitles.Chengming => new(key, "承明", 476, 476),
                NorthernWeiReignTitles.Taihe => new(key, "太和", 477, 499),
                NorthernWeiReignTitles.Jingming => new(key, "景明", 500, 503),
                NorthernWeiReignTitles.Zhengshi => new(key, "正始", 504, 508),
                NorthernWeiReignTitles.Yongping => new(key, "永平", 508, 512),
                NorthernWeiReignTitles.Yanchang => new(key, "延昌", 512, 515),
                NorthernWeiReignTitles.Xiping => new(key, "熙平", 516, 518),
                NorthernWeiReignTitles.Shengui => new(key, "神龟", 518, 520),
                NorthernWeiReignTitles.Zhengguang => new(key, "正光", 520, 525),
                NorthernWeiReignTitles.Xiaochang => new(key, "孝昌", 525, 528),
                NorthernWeiReignTitles.Wutai => new(key, "武泰", 528, 528),
                NorthernWeiReignTitles.Jianyi => new(key, "建义", 528, 528),
                NorthernWeiReignTitles.Yongan => new(key, "永安", 528, 530),
                NorthernWeiReignTitles.Jianming => new(key, "建明", 530, 531),
                NorthernWeiReignTitles.Putai => new(key, "普泰", 531, 532),
                NorthernWeiReignTitles.Zhongxing => new(key, "中兴", 531, 532),
                NorthernWeiReignTitles.YongxingAfterZhongxing => new(key, "永兴", 532, 532),
                NorthernWeiReignTitles.Yongxi => new(key, "永熙", 532, 534),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 东魏.
    /// </summary>
    public class EasternWeiInfo : BaseChineseDynastyInfo<EasternWeiReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EasternWeiInfo"/> class.
        /// </summary>
        internal EasternWeiInfo()
            : base("东魏", "Eastern Wei", "魏", 534, 550, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "동위");
            RegisterHistoriographicalDesignation("mn", "Зүүн Вэй");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เว่ย์ตะวันออก");
            RegisterHistoriographicalDesignation("vi", "Đông Ngụy");
            RegisterHistoriographicalDesignation("ja", "東魏");
            RegisterHistoriographicalDesignation("ru", "Восточная Вэй");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.EasternWei;

        /// <inheritdoc />
        public override ReignTitleInfo<EasternWeiReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天平" or "tianping" => EasternWeiReignTitles.Tianping,
                "元象" or "yuanxiang" => EasternWeiReignTitles.Yuanxiang,
                "兴和" or "xinghe" => EasternWeiReignTitles.Xinghe,
                "武定" or "wuding" => EasternWeiReignTitles.Wuding,
                _ => throw CreateOutOfReignTitleException<EasternWeiReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<EasternWeiReignTitles>? CreateReignTitle(EasternWeiReignTitles key)
        {
            return key switch
            {
                EasternWeiReignTitles.Tianping => new(key, "天平", 534, 537),
                EasternWeiReignTitles.Yuanxiang => new(key, "元象", 538, 539),
                EasternWeiReignTitles.Xinghe => new(key, "兴和", 539, 542),
                EasternWeiReignTitles.Wuding => new(key, "武定", 543, 550),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 西魏.
    /// </summary>
    public class WesternWeiInfo : BaseChineseDynastyInfo<WesternWeiReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternWeiInfo"/> class.
        /// </summary>
        internal WesternWeiInfo()
            : base("西魏", "Western Wei", "魏", 535, 557, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "서위");
            RegisterHistoriographicalDesignation("mn", "Баруун Вэй");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เว่ย์ตะวันตก");
            RegisterHistoriographicalDesignation("vi", "Tây Ngụy");
            RegisterHistoriographicalDesignation("ja", "西魏");
            RegisterHistoriographicalDesignation("ru", "Западная Вэй");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WesternWei;

        /// <inheritdoc />
        public override ReignTitleInfo<WesternWeiReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "大统" or "datong" => WesternWeiReignTitles.Datong,
                _ => throw CreateOutOfReignTitleException<WesternWeiReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WesternWeiReignTitles>? CreateReignTitle(WesternWeiReignTitles key)
        {
            return key switch
            {
                WesternWeiReignTitles.Datong => new(key, "大统", 535, 556),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北齐.
    /// </summary>
    public class NorthernQiInfo : BaseChineseDynastyInfo<NorthernQiReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernQiInfo"/> class.
        /// </summary>
        internal NorthernQiInfo()
            : base("北齐", "Northern Qi", "齐", 550, 577, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "북제");
            RegisterHistoriographicalDesignation("mn", "Умард Ци");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ฉีเหนือ");
            RegisterHistoriographicalDesignation("vi", "Bắc Tề");
            RegisterHistoriographicalDesignation("ja", "北斉");
            RegisterHistoriographicalDesignation("ru", "Северная Ци");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernQi;

        /// <inheritdoc />
        public override ReignTitleInfo<NorthernQiReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天保" or "tianbao" => NorthernQiReignTitles.Tianbao,
                "乾明" or "qianming" => NorthernQiReignTitles.Qianming,
                "皇建" or "huangjian" => NorthernQiReignTitles.Huangjian,
                "太宁" or "taining" => NorthernQiReignTitles.Taining,
                "河清" or "heqing" => NorthernQiReignTitles.Heqing,
                "天统" or "tiantong" => NorthernQiReignTitles.Tiantong,
                "武平" or "wuping" => NorthernQiReignTitles.Wuping,
                "隆化" or "longhua" => NorthernQiReignTitles.Longhua,
                "承光" or "chengguang" => NorthernQiReignTitles.Chengguang,
                _ => throw CreateOutOfReignTitleException<NorthernQiReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NorthernQiReignTitles>? CreateReignTitle(NorthernQiReignTitles key)
        {
            return key switch
            {
                NorthernQiReignTitles.Tianbao => new(key, "天保", 550, 559),
                NorthernQiReignTitles.Qianming => new(key, "乾明", 560, 560),
                NorthernQiReignTitles.Huangjian => new(key, "皇建", 560, 561),
                NorthernQiReignTitles.Taining => new(key, "太宁", 561, 562),
                NorthernQiReignTitles.Heqing => new(key, "河清", 562, 565),
                NorthernQiReignTitles.Tiantong => new(key, "天统", 565, 569),
                NorthernQiReignTitles.Wuping => new(key, "武平", 570, 576),
                NorthernQiReignTitles.Longhua => new(key, "隆化", 576, 576),
                NorthernQiReignTitles.Chengguang => new(key, "承光", 577, 577),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北周.
    /// </summary>
    public class NorthernZhouInfo : BaseChineseDynastyInfo<NorthernZhouReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernZhouInfo"/> class.
        /// </summary>
        internal NorthernZhouInfo()
            : base("北周", "Northern Zhou", "周", 557, 581, [ImperialChinaPeriods.NorthernAndSouthern])
        {
            RegisterHistoriographicalDesignation("ko", "북주");
            RegisterHistoriographicalDesignation("mn", "Умард Жоу");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์โจวเหนือ");
            RegisterHistoriographicalDesignation("vi", "Bắc Chu");
            RegisterHistoriographicalDesignation("ja", "北周");
            RegisterHistoriographicalDesignation("ru", "Северная Чжоу");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernZhou;

        /// <inheritdoc />
        public override ReignTitleInfo<NorthernZhouReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "武成" or "wucheng" => NorthernZhouReignTitles.Wucheng,
                "保定" or "baoding" => NorthernZhouReignTitles.Baoding,
                "天和" or "tianhe" => NorthernZhouReignTitles.Tianhe,
                "建德" or "jiande" => NorthernZhouReignTitles.Jiande,
                "宣政" or "xuanzheng" => NorthernZhouReignTitles.Xuanzheng,
                "大象" or "daxiang" => NorthernZhouReignTitles.Daxiang,
                "大定" or "dading" => NorthernZhouReignTitles.Dading,
                _ => throw CreateOutOfReignTitleException<NorthernZhouReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NorthernZhouReignTitles>? CreateReignTitle(NorthernZhouReignTitles key)
        {
            return key switch
            {
                NorthernZhouReignTitles.Wucheng => new(key, "武成", 559, 560),
                NorthernZhouReignTitles.Baoding => new(key, "保定", 561, 565),
                NorthernZhouReignTitles.Tianhe => new(key, "天和", 566, 572),
                NorthernZhouReignTitles.Jiande => new(key, "建德", 572, 578),
                NorthernZhouReignTitles.Xuanzheng => new(key, "宣政", 578, 578),
                NorthernZhouReignTitles.Daxiang => new(key, "大象", 579, 580),
                NorthernZhouReignTitles.Dading => new(key, "大定", 581, 581),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 隋.
    /// </summary>
    public class SuiInfo : BaseChineseDynastyInfo<SuiReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SuiInfo"/> class.
        /// </summary>
        internal SuiInfo()
            : base("隋", "Sui", "隋", 581, 618, [ImperialChinaPeriods.Sui])
        {
            RegisterHistoriographicalDesignation("ko", "수나라");
            RegisterHistoriographicalDesignation("mn", "Сүй");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์สุย");
            RegisterHistoriographicalDesignation("vi", "Nhà Tùy");
            RegisterHistoriographicalDesignation("ja", "隋");
            RegisterHistoriographicalDesignation("ru", "Суй");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Sui;

        /// <inheritdoc />
        public override ReignTitleInfo<SuiReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "开皇" or "kaihuang" => SuiReignTitles.Kaihuang,
                "仁寿" or "renshou" => SuiReignTitles.Renshou,
                "大业" or "daye" => SuiReignTitles.Daye,
                "义宁" or "yining" => SuiReignTitles.Yining,
                _ => throw CreateOutOfReignTitleException<SuiReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SuiReignTitles>? CreateReignTitle(SuiReignTitles key)
        {
            return key switch
            {
                SuiReignTitles.Kaihuang => new(key, "开皇", 581, 600),
                SuiReignTitles.Renshou => new(key, "仁寿", 601, 604),
                SuiReignTitles.Daye => new(key, "大业", 605, 618),
                SuiReignTitles.Yining => new(key, "义宁", 617, 618),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 唐.
    /// </summary>
    public class TangInfo : BaseChineseDynastyInfo<TangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TangInfo"/> class.
        /// </summary>
        internal TangInfo()
            : base("唐", "Tang", "唐", 618, 907, [ImperialChinaPeriods.Tang])
        {
            RegisterHistoriographicalDesignation("ko", "당나라");
            RegisterHistoriographicalDesignation("mn", "Тан");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ถัง");
            RegisterHistoriographicalDesignation("vi", "Nhà Đường");
            RegisterHistoriographicalDesignation("ja", "唐");
            RegisterHistoriographicalDesignation("ru", "Тан");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Tang;

        /// <inheritdoc />
        public override ReignTitleInfo<TangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "武德" or "wude" => TangReignTitles.Wude,
                "贞观" or "zhenguan" => TangReignTitles.Zhenguan,
                "永徽" or "yonghui" => TangReignTitles.Yonghui,
                "显庆" or "xianqing" => TangReignTitles.Xianqing,
                "龙朔" or "longshuo" => TangReignTitles.Longshuo,
                "麟德" or "linde" => TangReignTitles.Linde,
                "乾封" or "qianfeng" => TangReignTitles.Qianfeng,
                "总章" or "zongzhang" => TangReignTitles.Zongzhang,
                "咸亨" or "xianheng" => TangReignTitles.Xianheng,
                "上元" or "shangyuan" or "shangyuansuzong" => TangReignTitles.ShangyuanSuzong,
                "shangyuangaozong" => TangReignTitles.ShangyuanGaozong,
                "仪凤" or "yifeng" => TangReignTitles.Yifeng,
                "调露" or "tiaolu" => TangReignTitles.Tiaolu,
                "永隆" or "yonglong" => TangReignTitles.Yonglong,
                "开耀" or "kaiyao" => TangReignTitles.Kaiyao,
                "永淳" or "yongchun" => TangReignTitles.Yongchun,
                "弘道" or "hongdao" => TangReignTitles.Hongdao,
                "嗣圣" or "sisheng" => TangReignTitles.Sisheng,
                "文明" or "wenming" => TangReignTitles.Wenming,
                "光宅" or "guangzhai" => TangReignTitles.Guangzhai,
                "垂拱" or "chuigong" => TangReignTitles.Chuigong,
                "永昌" or "yongchang" => TangReignTitles.Yongchang,
                "载初" or "zaichu" => TangReignTitles.Zaichu,
                "天授" or "tianshou" => TangReignTitles.Tianshou,
                "如意" or "ruyi" => TangReignTitles.Ruyi,
                "长寿" or "changshou" => TangReignTitles.Changshou,
                "延载" or "yanzai" => TangReignTitles.Yanzai,
                "证圣" or "zhengsheng" => TangReignTitles.Zhengsheng,
                "天册万岁" or "tiancewansui" => TangReignTitles.TianceWansui,
                "万岁登封" or "wansuidengfeng" => TangReignTitles.WansuiDengfeng,
                "万岁通天" or "wansuitongtian" => TangReignTitles.WansuiTongtian,
                "神功" or "shengong" => TangReignTitles.Shengong,
                "圣历" or "shengli" => TangReignTitles.Shengli,
                "久视" or "jiushi" => TangReignTitles.Jiushi,
                "长安" or "changan" => TangReignTitles.ChangAn,
                "神龙" or "shenlong" => TangReignTitles.Shenlong,
                "景龙" or "jinglong" => TangReignTitles.Jinglong,
                "唐隆" or "tanglong" => TangReignTitles.Tanglong,
                "景云" or "jingyun" => TangReignTitles.Jingyun,
                "太极" or "taiji" => TangReignTitles.Taiji,
                "延和" or "yanhe" => TangReignTitles.Yanhe,
                "先天" or "xiantian" => TangReignTitles.Xiantian,
                "开元" or "kaiyuan" => TangReignTitles.Kaiyuan,
                "天宝" or "tianbao" => TangReignTitles.Tianbao,
                "至德" or "zhide" => TangReignTitles.Zhide,
                "乾元" or "qianyuan" => TangReignTitles.Qianyuan,
                "宝应" or "baoying" => TangReignTitles.Baoying,
                "广德" or "guangde" => TangReignTitles.Guangde,
                "永泰" or "yongtai" => TangReignTitles.Yongtai,
                "大历" or "dali" => TangReignTitles.Dali,
                "建中" or "jianzhong" => TangReignTitles.Jianzhong,
                "兴元" or "xingyuan" => TangReignTitles.Xingyuan,
                "贞元" or "zhenyuan" => TangReignTitles.Zhenyuan,
                "永贞" or "yongzhen" => TangReignTitles.Yongzhen,
                "元和" or "yuanhe" => TangReignTitles.Yuanhe,
                "长庆" or "changqing" => TangReignTitles.Changqing,
                "宝历" or "baoli" => TangReignTitles.Baoli,
                "大和" or "dahe" => TangReignTitles.Dahe,
                "开成" or "kaicheng" => TangReignTitles.Kaicheng,
                "会昌" or "huichang" => TangReignTitles.Huichang,
                "大中" or "dazhong" => TangReignTitles.Dazhong,
                "咸通" or "xiantong" => TangReignTitles.Xiantong,
                "乾符" or "qianfu" => TangReignTitles.Qianfu,
                "广明" or "guangming" => TangReignTitles.Guangming,
                "中和" or "zhonghe" => TangReignTitles.Zhonghe,
                "光启" or "guangqi" => TangReignTitles.Guangqi,
                "文德" or "wende" => TangReignTitles.Wende,
                "龙纪" or "longji" => TangReignTitles.Longji,
                "大顺" or "dashun" => TangReignTitles.Dashun,
                "景福" or "jingfu" => TangReignTitles.Jingfu,
                "乾宁" or "qianning" => TangReignTitles.Qianning,
                "光化" or "guanghua" => TangReignTitles.Guanghua,
                "天复" or "tianfu" => TangReignTitles.Tianfu,
                "天祐" or "tianyou" => TangReignTitles.Tianyou,
                _ => throw CreateOutOfReignTitleException<TangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<TangReignTitles>? CreateReignTitle(TangReignTitles key)
        {
            return key switch
            {
                TangReignTitles.Wude => new(key, "武德", 618, 626),
                TangReignTitles.Zhenguan => new(key, "贞观", 627, 649),
                TangReignTitles.Yonghui => new(key, "永徽", 650, 655),
                TangReignTitles.Xianqing => new(key, "显庆", 656, 661),
                TangReignTitles.Longshuo => new(key, "龙朔", 661, 663),
                TangReignTitles.Linde => new(key, "麟德", 664, 665),
                TangReignTitles.Qianfeng => new(key, "乾封", 666, 668),
                TangReignTitles.Zongzhang => new(key, "总章", 668, 670),
                TangReignTitles.Xianheng => new(key, "咸亨", 670, 674),
                TangReignTitles.ShangyuanGaozong => new(key, "上元", 674, 676),
                TangReignTitles.Yifeng => new(key, "仪凤", 676, 679),
                TangReignTitles.Tiaolu => new(key, "调露", 679, 680),
                TangReignTitles.Yonglong => new(key, "永隆", 680, 681),
                TangReignTitles.Kaiyao => new(key, "开耀", 681, 682),
                TangReignTitles.Yongchun => new(key, "永淳", 682, 683),
                TangReignTitles.Hongdao => new(key, "弘道", 683, 684),
                TangReignTitles.Sisheng => new(key, "嗣圣", 684, 684),
                TangReignTitles.Wenming => new(key, "文明", 684, 684),
                TangReignTitles.Guangzhai => new(key, "光宅", 684, 685),
                TangReignTitles.Chuigong => new(key, "垂拱", 685, 689),
                TangReignTitles.Yongchang => new(key, "永昌", 689, 689),
                TangReignTitles.Zaichu => new(key, "载初", 689, 690),
                TangReignTitles.Tianshou => new(key, "天授", 690, 692),
                TangReignTitles.Ruyi => new(key, "如意", 692, 692),
                TangReignTitles.Changshou => new(key, "长寿", 692, 694),
                TangReignTitles.Yanzai => new(key, "延载", 694, 694),
                TangReignTitles.Zhengsheng => new(key, "证圣", 694, 695),
                TangReignTitles.TianceWansui => new(key, "天册万岁", 695, 696),
                TangReignTitles.WansuiDengfeng => new(key, "万岁登封", 696, 696),
                TangReignTitles.WansuiTongtian => new(key, "万岁通天", 696, 697),
                TangReignTitles.Shengong => new(key, "神功", 697, 697),
                TangReignTitles.Shengli => new(key, "圣历", 698, 700),
                TangReignTitles.Jiushi => new(key, "久视", 700, 701),
                TangReignTitles.ChangAn => new(key, "长安", 701, 705),
                TangReignTitles.Shenlong => new(key, "神龙", 705, 707),
                TangReignTitles.Jinglong => new(key, "景龙", 707, 710),
                TangReignTitles.Tanglong => new(key, "唐隆", 710, 710),
                TangReignTitles.Jingyun => new(key, "景云", 710, 712),
                TangReignTitles.Taiji => new(key, "太极", 712, 712),
                TangReignTitles.Yanhe => new(key, "延和", 712, 712),
                TangReignTitles.Xiantian => new(key, "先天", 712, 713),
                TangReignTitles.Kaiyuan => new(key, "开元", 713, 742),
                TangReignTitles.Tianbao => new(key, "天宝", 742, 756),
                TangReignTitles.Zhide => new(key, "至德", 756, 758),
                TangReignTitles.Qianyuan => new(key, "乾元", 758, 760),
                TangReignTitles.ShangyuanSuzong => new(key, "上元", 760, 761),
                TangReignTitles.Baoying => new(key, "宝应", 762, 763),
                TangReignTitles.Guangde => new(key, "广德", 763, 765),
                TangReignTitles.Yongtai => new(key, "永泰", 765, 766),
                TangReignTitles.Dali => new(key, "大历", 766, 780),
                TangReignTitles.Jianzhong => new(key, "建中", 780, 784),
                TangReignTitles.Xingyuan => new(key, "兴元", 784, 784),
                TangReignTitles.Zhenyuan => new(key, "贞元", 785, 805),
                TangReignTitles.Yongzhen => new(key, "永贞", 805, 805),
                TangReignTitles.Yuanhe => new(key, "元和", 806, 821),
                TangReignTitles.Changqing => new(key, "长庆", 821, 824),
                TangReignTitles.Baoli => new(key, "宝历", 825, 827),
                TangReignTitles.Dahe => new(key, "大和", 827, 836),
                TangReignTitles.Kaicheng => new(key, "开成", 836, 840),
                TangReignTitles.Huichang => new(key, "会昌", 841, 846),
                TangReignTitles.Dazhong => new(key, "大中", 847, 860),
                TangReignTitles.Xiantong => new(key, "咸通", 860, 874),
                TangReignTitles.Qianfu => new(key, "乾符", 874, 879),
                TangReignTitles.Guangming => new(key, "广明", 880, 881),
                TangReignTitles.Zhonghe => new(key, "中和", 881, 885),
                TangReignTitles.Guangqi => new(key, "光启", 885, 888),
                TangReignTitles.Wende => new(key, "文德", 888, 888),
                TangReignTitles.Longji => new(key, "龙纪", 889, 889),
                TangReignTitles.Dashun => new(key, "大顺", 890, 891),
                TangReignTitles.Jingfu => new(key, "景福", 892, 893),
                TangReignTitles.Qianning => new(key, "乾宁", 894, 898),
                TangReignTitles.Guanghua => new(key, "光化", 898, 900),
                TangReignTitles.Tianfu => new(key, "天复", 901, 904),
                TangReignTitles.Tianyou => new(key, "天祐", 904, 907),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 武周.
    /// </summary>
    public class WuZhouInfo : BaseChineseDynastyInfo<TangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WuZhouInfo"/> class.
        /// </summary>
        internal WuZhouInfo()
            : base("武周", "Wu Zhou", "周", 690, 705, [ImperialChinaPeriods.Tang])
        {
            RegisterHistoriographicalDesignation("ko", "무주");
            RegisterHistoriographicalDesignation("mn", "У Жоу");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์อู่โจว");
            RegisterHistoriographicalDesignation("vi", "Võ Chu");
            RegisterHistoriographicalDesignation("ja", "武周");
            RegisterHistoriographicalDesignation("ru", "У Чжоу");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WuZhou;

        /// <inheritdoc />
        public override ReignTitleInfo<TangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "武德" or "wude" => TangReignTitles.Wude,
                "贞观" or "zhenguan" => TangReignTitles.Zhenguan,
                "永徽" or "yonghui" => TangReignTitles.Yonghui,
                "显庆" or "xianqing" => TangReignTitles.Xianqing,
                "龙朔" or "longshuo" => TangReignTitles.Longshuo,
                "麟德" or "linde" => TangReignTitles.Linde,
                "乾封" or "qianfeng" => TangReignTitles.Qianfeng,
                "总章" or "zongzhang" => TangReignTitles.Zongzhang,
                "咸亨" or "xianheng" => TangReignTitles.Xianheng,
                "上元" or "shangyuan" or "shangyuansuzong" => TangReignTitles.ShangyuanSuzong,
                "shangyuangaozong" => TangReignTitles.ShangyuanGaozong,
                "仪凤" or "yifeng" => TangReignTitles.Yifeng,
                "调露" or "tiaolu" => TangReignTitles.Tiaolu,
                "永隆" or "yonglong" => TangReignTitles.Yonglong,
                "开耀" or "kaiyao" => TangReignTitles.Kaiyao,
                "永淳" or "yongchun" => TangReignTitles.Yongchun,
                "弘道" or "hongdao" => TangReignTitles.Hongdao,
                "嗣圣" or "sisheng" => TangReignTitles.Sisheng,
                "文明" or "wenming" => TangReignTitles.Wenming,
                "光宅" or "guangzhai" => TangReignTitles.Guangzhai,
                "垂拱" or "chuigong" => TangReignTitles.Chuigong,
                "永昌" or "yongchang" => TangReignTitles.Yongchang,
                "载初" or "zaichu" => TangReignTitles.Zaichu,
                "天授" or "tianshou" => TangReignTitles.Tianshou,
                "如意" or "ruyi" => TangReignTitles.Ruyi,
                "长寿" or "changshou" => TangReignTitles.Changshou,
                "延载" or "yanzai" => TangReignTitles.Yanzai,
                "证圣" or "zhengsheng" => TangReignTitles.Zhengsheng,
                "天册万岁" or "tiancewansui" => TangReignTitles.TianceWansui,
                "万岁登封" or "wansuidengfeng" => TangReignTitles.WansuiDengfeng,
                "万岁通天" or "wansuitongtian" => TangReignTitles.WansuiTongtian,
                "神功" or "shengong" => TangReignTitles.Shengong,
                "圣历" or "shengli" => TangReignTitles.Shengli,
                "久视" or "jiushi" => TangReignTitles.Jiushi,
                "长安" or "changan" => TangReignTitles.ChangAn,
                "神龙" or "shenlong" => TangReignTitles.Shenlong,
                "景龙" or "jinglong" => TangReignTitles.Jinglong,
                "唐隆" or "tanglong" => TangReignTitles.Tanglong,
                "景云" or "jingyun" => TangReignTitles.Jingyun,
                "太极" or "taiji" => TangReignTitles.Taiji,
                "延和" or "yanhe" => TangReignTitles.Yanhe,
                "先天" or "xiantian" => TangReignTitles.Xiantian,
                "开元" or "kaiyuan" => TangReignTitles.Kaiyuan,
                "天宝" or "tianbao" => TangReignTitles.Tianbao,
                "至德" or "zhide" => TangReignTitles.Zhide,
                "乾元" or "qianyuan" => TangReignTitles.Qianyuan,
                "宝应" or "baoying" => TangReignTitles.Baoying,
                "广德" or "guangde" => TangReignTitles.Guangde,
                "永泰" or "yongtai" => TangReignTitles.Yongtai,
                "大历" or "dali" => TangReignTitles.Dali,
                "建中" or "jianzhong" => TangReignTitles.Jianzhong,
                "兴元" or "xingyuan" => TangReignTitles.Xingyuan,
                "贞元" or "zhenyuan" => TangReignTitles.Zhenyuan,
                "永贞" or "yongzhen" => TangReignTitles.Yongzhen,
                "元和" or "yuanhe" => TangReignTitles.Yuanhe,
                "长庆" or "changqing" => TangReignTitles.Changqing,
                "宝历" or "baoli" => TangReignTitles.Baoli,
                "大和" or "dahe" => TangReignTitles.Dahe,
                "开成" or "kaicheng" => TangReignTitles.Kaicheng,
                "会昌" or "huichang" => TangReignTitles.Huichang,
                "大中" or "dazhong" => TangReignTitles.Dazhong,
                "咸通" or "xiantong" => TangReignTitles.Xiantong,
                "乾符" or "qianfu" => TangReignTitles.Qianfu,
                "广明" or "guangming" => TangReignTitles.Guangming,
                "中和" or "zhonghe" => TangReignTitles.Zhonghe,
                "光启" or "guangqi" => TangReignTitles.Guangqi,
                "文德" or "wende" => TangReignTitles.Wende,
                "龙纪" or "longji" => TangReignTitles.Longji,
                "大顺" or "dashun" => TangReignTitles.Dashun,
                "景福" or "jingfu" => TangReignTitles.Jingfu,
                "乾宁" or "qianning" => TangReignTitles.Qianning,
                "光化" or "guanghua" => TangReignTitles.Guanghua,
                "天复" or "tianfu" => TangReignTitles.Tianfu,
                "天祐" or "tianyou" => TangReignTitles.Tianyou,
                _ => throw CreateOutOfReignTitleException<TangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<TangReignTitles>? CreateReignTitle(TangReignTitles key)
        {
            return key switch
            {
                TangReignTitles.Wude => new(key, "武德", 618, 626),
                TangReignTitles.Zhenguan => new(key, "贞观", 627, 649),
                TangReignTitles.Yonghui => new(key, "永徽", 650, 655),
                TangReignTitles.Xianqing => new(key, "显庆", 656, 661),
                TangReignTitles.Longshuo => new(key, "龙朔", 661, 663),
                TangReignTitles.Linde => new(key, "麟德", 664, 665),
                TangReignTitles.Qianfeng => new(key, "乾封", 666, 668),
                TangReignTitles.Zongzhang => new(key, "总章", 668, 670),
                TangReignTitles.Xianheng => new(key, "咸亨", 670, 674),
                TangReignTitles.ShangyuanGaozong => new(key, "上元", 674, 676),
                TangReignTitles.Yifeng => new(key, "仪凤", 676, 679),
                TangReignTitles.Tiaolu => new(key, "调露", 679, 680),
                TangReignTitles.Yonglong => new(key, "永隆", 680, 681),
                TangReignTitles.Kaiyao => new(key, "开耀", 681, 682),
                TangReignTitles.Yongchun => new(key, "永淳", 682, 683),
                TangReignTitles.Hongdao => new(key, "弘道", 683, 684),
                TangReignTitles.Sisheng => new(key, "嗣圣", 684, 684),
                TangReignTitles.Wenming => new(key, "文明", 684, 684),
                TangReignTitles.Guangzhai => new(key, "光宅", 684, 685),
                TangReignTitles.Chuigong => new(key, "垂拱", 685, 689),
                TangReignTitles.Yongchang => new(key, "永昌", 689, 689),
                TangReignTitles.Zaichu => new(key, "载初", 689, 690),
                TangReignTitles.Tianshou => new(key, "天授", 690, 692),
                TangReignTitles.Ruyi => new(key, "如意", 692, 692),
                TangReignTitles.Changshou => new(key, "长寿", 692, 694),
                TangReignTitles.Yanzai => new(key, "延载", 694, 694),
                TangReignTitles.Zhengsheng => new(key, "证圣", 694, 695),
                TangReignTitles.TianceWansui => new(key, "天册万岁", 695, 696),
                TangReignTitles.WansuiDengfeng => new(key, "万岁登封", 696, 696),
                TangReignTitles.WansuiTongtian => new(key, "万岁通天", 696, 697),
                TangReignTitles.Shengong => new(key, "神功", 697, 697),
                TangReignTitles.Shengli => new(key, "圣历", 698, 700),
                TangReignTitles.Jiushi => new(key, "久视", 700, 701),
                TangReignTitles.ChangAn => new(key, "长安", 701, 705),
                TangReignTitles.Shenlong => new(key, "神龙", 705, 707),
                TangReignTitles.Jinglong => new(key, "景龙", 707, 710),
                TangReignTitles.Tanglong => new(key, "唐隆", 710, 710),
                TangReignTitles.Jingyun => new(key, "景云", 710, 712),
                TangReignTitles.Taiji => new(key, "太极", 712, 712),
                TangReignTitles.Yanhe => new(key, "延和", 712, 712),
                TangReignTitles.Xiantian => new(key, "先天", 712, 713),
                TangReignTitles.Kaiyuan => new(key, "开元", 713, 742),
                TangReignTitles.Tianbao => new(key, "天宝", 742, 756),
                TangReignTitles.Zhide => new(key, "至德", 756, 758),
                TangReignTitles.Qianyuan => new(key, "乾元", 758, 760),
                TangReignTitles.ShangyuanSuzong => new(key, "上元", 760, 761),
                TangReignTitles.Baoying => new(key, "宝应", 762, 763),
                TangReignTitles.Guangde => new(key, "广德", 763, 765),
                TangReignTitles.Yongtai => new(key, "永泰", 765, 766),
                TangReignTitles.Dali => new(key, "大历", 766, 780),
                TangReignTitles.Jianzhong => new(key, "建中", 780, 784),
                TangReignTitles.Xingyuan => new(key, "兴元", 784, 784),
                TangReignTitles.Zhenyuan => new(key, "贞元", 785, 805),
                TangReignTitles.Yongzhen => new(key, "永贞", 805, 805),
                TangReignTitles.Yuanhe => new(key, "元和", 806, 821),
                TangReignTitles.Changqing => new(key, "长庆", 821, 824),
                TangReignTitles.Baoli => new(key, "宝历", 825, 827),
                TangReignTitles.Dahe => new(key, "大和", 827, 836),
                TangReignTitles.Kaicheng => new(key, "开成", 836, 840),
                TangReignTitles.Huichang => new(key, "会昌", 841, 846),
                TangReignTitles.Dazhong => new(key, "大中", 847, 860),
                TangReignTitles.Xiantong => new(key, "咸通", 860, 874),
                TangReignTitles.Qianfu => new(key, "乾符", 874, 879),
                TangReignTitles.Guangming => new(key, "广明", 880, 881),
                TangReignTitles.Zhonghe => new(key, "中和", 881, 885),
                TangReignTitles.Guangqi => new(key, "光启", 885, 888),
                TangReignTitles.Wende => new(key, "文德", 888, 888),
                TangReignTitles.Longji => new(key, "龙纪", 889, 889),
                TangReignTitles.Dashun => new(key, "大顺", 890, 891),
                TangReignTitles.Jingfu => new(key, "景福", 892, 893),
                TangReignTitles.Qianning => new(key, "乾宁", 894, 898),
                TangReignTitles.Guanghua => new(key, "光化", 898, 900),
                TangReignTitles.Tianfu => new(key, "天复", 901, 904),
                TangReignTitles.Tianyou => new(key, "天祐", 904, 907),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后梁.
    /// </summary>
    public class LaterLiangOfFiveDynastiesInfo : BaseChineseDynastyInfo<LaterLiangOfFiveDynastiesReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterLiangOfFiveDynastiesInfo"/> class.
        /// </summary>
        internal LaterLiangOfFiveDynastiesInfo()
            : base("后梁", "Later Liang", "梁", 907, 923, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "후량");
            RegisterHistoriographicalDesignation("mn", "Хожуу Лян");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เหลียงยุคหลัง");
            RegisterHistoriographicalDesignation("vi", "Hậu Lương");
            RegisterHistoriographicalDesignation("ja", "後梁");
            RegisterHistoriographicalDesignation("ru", "Поздняя Лян");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterLiang;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterLiangOfFiveDynastiesReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "开平" or "kaiping" => LaterLiangOfFiveDynastiesReignTitles.Kaiping,
                "乾化" or "qianhua" => LaterLiangOfFiveDynastiesReignTitles.Qianhua,
                "凤历" or "fengli" => LaterLiangOfFiveDynastiesReignTitles.Fengli,
                "贞明" or "zhenming" => LaterLiangOfFiveDynastiesReignTitles.Zhenming,
                "龙德" or "longde" => LaterLiangOfFiveDynastiesReignTitles.Longde,
                _ => throw CreateOutOfReignTitleException<LaterLiangOfFiveDynastiesReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterLiangOfFiveDynastiesReignTitles>? CreateReignTitle(LaterLiangOfFiveDynastiesReignTitles key)
        {
            return key switch
            {
                LaterLiangOfFiveDynastiesReignTitles.Kaiping => new(key, "开平", 907, 911),
                LaterLiangOfFiveDynastiesReignTitles.Qianhua => new(key, "乾化", 911, 915),
                LaterLiangOfFiveDynastiesReignTitles.Fengli => new(key, "凤历", 913, 913),
                LaterLiangOfFiveDynastiesReignTitles.Zhenming => new(key, "贞明", 915, 921),
                LaterLiangOfFiveDynastiesReignTitles.Longde => new(key, "龙德", 921, 923),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后唐.
    /// </summary>
    public class LaterTangInfo : BaseChineseDynastyInfo<LaterTangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterTangInfo"/> class.
        /// </summary>
        internal LaterTangInfo()
            : base("后唐", "Later Tang", "唐", 923, 936, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "후당");
            RegisterHistoriographicalDesignation("mn", "Хожуу Тан");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ถังยุคหลัง");
            RegisterHistoriographicalDesignation("vi", "Hậu Đường");
            RegisterHistoriographicalDesignation("ja", "後唐");
            RegisterHistoriographicalDesignation("ru", "Поздняя Тан");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterTang;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterTangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "同光" or "tongguang" => LaterTangReignTitles.Tongguang,
                "天成" or "tiancheng" => LaterTangReignTitles.Tiancheng,
                "长兴" or "changxing" => LaterTangReignTitles.Changxing,
                "应顺" or "yingshun" => LaterTangReignTitles.Yingshun,
                "清泰" or "qingtai" => LaterTangReignTitles.Qingtai,
                _ => throw CreateOutOfReignTitleException<LaterTangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterTangReignTitles>? CreateReignTitle(LaterTangReignTitles key)
        {
            return key switch
            {
                LaterTangReignTitles.Tongguang => new(key, "同光", 923, 926),
                LaterTangReignTitles.Tiancheng => new(key, "天成", 926, 930),
                LaterTangReignTitles.Changxing => new(key, "长兴", 930, 934),
                LaterTangReignTitles.Yingshun => new(key, "应顺", 934, 934),
                LaterTangReignTitles.Qingtai => new(key, "清泰", 934, 936),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后晋.
    /// </summary>
    public class LaterJinOfFiveDynastiesInfo : BaseChineseDynastyInfo<LaterJinOfFiveDynastiesReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterJinOfFiveDynastiesInfo"/> class.
        /// </summary>
        internal LaterJinOfFiveDynastiesInfo()
            : base("后晋", "Later Jin", "晋", 936, 947, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "후진");
            RegisterHistoriographicalDesignation("mn", "Хожуу Жинь");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์จิ้นยุคหลัง");
            RegisterHistoriographicalDesignation("vi", "Hậu Tấn");
            RegisterHistoriographicalDesignation("ja", "後晋");
            RegisterHistoriographicalDesignation("ru", "Поздняя Цзинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterJinOfFiveDynasties;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterJinOfFiveDynastiesReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天福" or "tianfu" => LaterJinOfFiveDynastiesReignTitles.Tianfu,
                "开运" or "kaiyun" => LaterJinOfFiveDynastiesReignTitles.Kaiyun,
                _ => throw CreateOutOfReignTitleException<LaterJinOfFiveDynastiesReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterJinOfFiveDynastiesReignTitles>? CreateReignTitle(LaterJinOfFiveDynastiesReignTitles key)
        {
            return key switch
            {
                LaterJinOfFiveDynastiesReignTitles.Tianfu => new(key, "天福", 936, 944),
                LaterJinOfFiveDynastiesReignTitles.Kaiyun => new(key, "开运", 944, 947),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后汉.
    /// </summary>
    public class LaterHanInfo : BaseChineseDynastyInfo<LaterHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterHanInfo"/> class.
        /// </summary>
        internal LaterHanInfo()
            : base("后汉", "Later Han", "汉", 947, 951, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "후한");
            RegisterHistoriographicalDesignation("mn", "Хожуу Хань");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ฮั่นยุคหลัง");
            RegisterHistoriographicalDesignation("vi", "Hậu Hán");
            RegisterHistoriographicalDesignation("ja", "後漢");
            RegisterHistoriographicalDesignation("ru", "Поздняя Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterHan;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterHanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天福" or "tianfu" => LaterHanReignTitles.Tianfu,
                "乾祐" or "qianyou" => LaterHanReignTitles.Qianyou,
                _ => throw CreateOutOfReignTitleException<LaterHanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterHanReignTitles>? CreateReignTitle(LaterHanReignTitles key)
        {
            return key switch
            {
                LaterHanReignTitles.Tianfu => new(key, "天福", 947, 947),
                LaterHanReignTitles.Qianyou => new(key, "乾祐", 948, 951),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后周.
    /// </summary>
    public class LaterZhouInfo : BaseChineseDynastyInfo<LaterZhouReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterZhouInfo"/> class.
        /// </summary>
        internal LaterZhouInfo()
            : base("后周", "Later Zhou", "周", 951, 960, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "후주");
            RegisterHistoriographicalDesignation("mn", "Хожуу Жоу");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์โจวยุคหลัง");
            RegisterHistoriographicalDesignation("vi", "Hậu Chu");
            RegisterHistoriographicalDesignation("ja", "後周");
            RegisterHistoriographicalDesignation("ru", "Поздняя Чжоу");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterZhou;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterZhouReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "广顺" or "guangshun" => LaterZhouReignTitles.Guangshun,
                "显德" or "xiande" => LaterZhouReignTitles.Xiande,
                _ => throw CreateOutOfReignTitleException<LaterZhouReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterZhouReignTitles>? CreateReignTitle(LaterZhouReignTitles key)
        {
            return key switch
            {
                LaterZhouReignTitles.Guangshun => new(key, "广顺", 951, 953),
                LaterZhouReignTitles.Xiande => new(key, "显德", 954, 960),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 杨吴.
    /// </summary>
    public class WuOfTenKingdomsInfo : BaseChineseDynastyInfo<WuOfTenKingdomsReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WuOfTenKingdomsInfo"/> class.
        /// </summary>
        internal WuOfTenKingdomsInfo()
            : base("杨吴", "Yang Wu", "吴", 902, 937, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "양오");
            RegisterHistoriographicalDesignation("mn", "Ян У");
            RegisterHistoriographicalDesignation("th", "อู๋ใต้");
            RegisterHistoriographicalDesignation("vi", "Dương Ngô");
            RegisterHistoriographicalDesignation("ja", "楊呉");
            RegisterHistoriographicalDesignation("ru", "Ян У");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.YangWu;

        /// <inheritdoc />
        public override ReignTitleInfo<WuOfTenKingdomsReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天祐" or "tianyou" => WuOfTenKingdomsReignTitles.Tianyou,
                "武义" or "wuyi" => WuOfTenKingdomsReignTitles.Wuyi,
                "顺义" or "shunyi" => WuOfTenKingdomsReignTitles.Shunyi,
                "乾贞" or "qianzhen" => WuOfTenKingdomsReignTitles.Qianzhen,
                "大和" or "dahe" => WuOfTenKingdomsReignTitles.Dahe,
                "天祚" or "tianzuo" => WuOfTenKingdomsReignTitles.Tianzuo,
                _ => throw CreateOutOfReignTitleException<WuOfTenKingdomsReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WuOfTenKingdomsReignTitles>? CreateReignTitle(WuOfTenKingdomsReignTitles key)
        {
            return key switch
            {
                WuOfTenKingdomsReignTitles.Tianyou => new(key, "天祐", 907, 919),
                WuOfTenKingdomsReignTitles.Wuyi => new(key, "武义", 919, 921),
                WuOfTenKingdomsReignTitles.Shunyi => new(key, "顺义", 921, 927),
                WuOfTenKingdomsReignTitles.Qianzhen => new(key, "乾贞", 927, 929),
                WuOfTenKingdomsReignTitles.Dahe => new(key, "大和", 929, 935),
                WuOfTenKingdomsReignTitles.Tianzuo => new(key, "天祚", 935, 937),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 南唐.
    /// </summary>
    public class SouthernTangInfo : BaseChineseDynastyInfo<SouthernTangReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernTangInfo"/> class.
        /// </summary>
        internal SouthernTangInfo()
            : base("南唐", "Southern Tang", "唐", 937, 975, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "남당");
            RegisterHistoriographicalDesignation("mn", "Өмнөд Тан");
            RegisterHistoriographicalDesignation("th", "ถังใต้");
            RegisterHistoriographicalDesignation("vi", "Nam Đường");
            RegisterHistoriographicalDesignation("ja", "南唐");
            RegisterHistoriographicalDesignation("ru", "Южная Тан");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.SouthernTang;

        /// <inheritdoc />
        public override ReignTitleInfo<SouthernTangReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "昇元" or "shengyuan" => SouthernTangReignTitles.Shengyuan,
                "保大" or "baoda" => SouthernTangReignTitles.Baoda,
                "中兴" or "zhongxing" => SouthernTangReignTitles.Zhongxing,
                "交泰" or "jiaotai" => SouthernTangReignTitles.Jiaotai,
                _ => throw CreateOutOfReignTitleException<SouthernTangReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SouthernTangReignTitles>? CreateReignTitle(SouthernTangReignTitles key)
        {
            return key switch
            {
                SouthernTangReignTitles.Shengyuan => new(key, "昇元", 937, 943),
                SouthernTangReignTitles.Baoda => new(key, "保大", 943, 957),
                SouthernTangReignTitles.Zhongxing => new(key, "中兴", 958, 958),
                SouthernTangReignTitles.Jiaotai => new(key, "交泰", 958, 958),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 前蜀.
    /// </summary>
    public class FormerShuInfo : BaseChineseDynastyInfo<FormerShuReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormerShuInfo"/> class.
        /// </summary>
        internal FormerShuInfo()
            : base("前蜀", "Former Shu", "蜀", 907, 925, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "전촉");
            RegisterHistoriographicalDesignation("mn", "Түрүү Шу");
            RegisterHistoriographicalDesignation("th", "เฉียนสู่");
            RegisterHistoriographicalDesignation("vi", "Tiền Thục");
            RegisterHistoriographicalDesignation("ja", "前蜀");
            RegisterHistoriographicalDesignation("ru", "Ранняя Шу");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.FormerShu;

        /// <inheritdoc />
        public override ReignTitleInfo<FormerShuReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "武成" or "wucheng" => FormerShuReignTitles.Wucheng,
                "永平" or "yongping" => FormerShuReignTitles.Yongping,
                "通正" or "tongzheng" => FormerShuReignTitles.Tongzheng,
                "天汉" or "tianhan" => FormerShuReignTitles.Tianhan,
                "光天" or "guangtian" => FormerShuReignTitles.Guangtian,
                "乾德" or "qiande" => FormerShuReignTitles.Qiande,
                "咸康" or "xiankang" => FormerShuReignTitles.Xiankang,
                _ => throw CreateOutOfReignTitleException<FormerShuReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<FormerShuReignTitles>? CreateReignTitle(FormerShuReignTitles key)
        {
            return key switch
            {
                FormerShuReignTitles.Wucheng => new(key, "武成", 908, 910),
                FormerShuReignTitles.Yongping => new(key, "永平", 911, 915),
                FormerShuReignTitles.Tongzheng => new(key, "通正", 916, 916),
                FormerShuReignTitles.Tianhan => new(key, "天汉", 917, 917),
                FormerShuReignTitles.Guangtian => new(key, "光天", 918, 918),
                FormerShuReignTitles.Qiande => new(key, "乾德", 919, 924),
                FormerShuReignTitles.Xiankang => new(key, "咸康", 925, 925),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 后蜀.
    /// </summary>
    public class LaterShuInfo : BaseChineseDynastyInfo<LaterShuReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterShuInfo"/> class.
        /// </summary>
        internal LaterShuInfo()
            : base("后蜀", "Later Shu", "蜀", 934, 965, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "후촉");
            RegisterHistoriographicalDesignation("mn", "Хожуу Шу");
            RegisterHistoriographicalDesignation("th", "โฮ่วสู่");
            RegisterHistoriographicalDesignation("vi", "Hậu Thục");
            RegisterHistoriographicalDesignation("ja", "後蜀");
            RegisterHistoriographicalDesignation("ru", "Поздняя Шу");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterShu;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterShuReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "明德" or "mingde" => LaterShuReignTitles.Mingde,
                "广政" or "guangzheng" => LaterShuReignTitles.Guangzheng,
                _ => throw CreateOutOfReignTitleException<LaterShuReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterShuReignTitles>? CreateReignTitle(LaterShuReignTitles key)
        {
            return key switch
            {
                LaterShuReignTitles.Mingde => new(key, "明德", 934, 938),
                LaterShuReignTitles.Guangzheng => new(key, "广政", 938, 965),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 吴越.
    /// </summary>
    public class WuyueInfo : BaseChineseDynastyInfo<WuyueReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WuyueInfo"/> class.
        /// </summary>
        internal WuyueInfo()
            : base("吴越", "Wuyue", "吴越", 907, 978, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "오월");
            RegisterHistoriographicalDesignation("mn", "Уюэ");
            RegisterHistoriographicalDesignation("th", "อู๋เยฺว่");
            RegisterHistoriographicalDesignation("vi", "Ngô Việt");
            RegisterHistoriographicalDesignation("ja", "呉越");
            RegisterHistoriographicalDesignation("ru", "У Юэ");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Wuyue;

        /// <inheritdoc />
        public override ReignTitleInfo<WuyueReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天宝" or "tianbao" => WuyueReignTitles.Tianbao,
                "宝大" or "baoda" => WuyueReignTitles.Baoda,
                "宝正" or "baozheng" => WuyueReignTitles.Baozheng,
                _ => throw CreateOutOfReignTitleException<WuyueReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WuyueReignTitles>? CreateReignTitle(WuyueReignTitles key)
        {
            return key switch
            {
                WuyueReignTitles.Tianbao => new(key, "天宝", 908, 912),
                WuyueReignTitles.Baoda => new(key, "宝大", 924, 925),
                WuyueReignTitles.Baozheng => new(key, "宝正", 926, 931),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 闽.
    /// </summary>
    public class MinInfo : BaseChineseDynastyInfo<MinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MinInfo"/> class.
        /// </summary>
        internal MinInfo()
            : base("闽", "Min", "闽", 909, 945, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "민");
            RegisterHistoriographicalDesignation("mn", "Минь улс");
            RegisterHistoriographicalDesignation("th", "หมิ่น");
            RegisterHistoriographicalDesignation("vi", "Mân");
            RegisterHistoriographicalDesignation("ja", "閩");
            RegisterHistoriographicalDesignation("ru", "Минь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Min;

        /// <inheritdoc />
        public override ReignTitleInfo<MinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "龙启" or "longqi" => MinReignTitles.Longqi,
                "永和" or "yonghe" => MinReignTitles.Yonghe,
                "通文" or "tongwen" => MinReignTitles.Tongwen,
                "永隆" or "yonglong" => MinReignTitles.Yonglong,
                "天德" or "tiande" => MinReignTitles.Tiande,
                _ => throw CreateOutOfReignTitleException<MinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<MinReignTitles>? CreateReignTitle(MinReignTitles key)
        {
            return key switch
            {
                MinReignTitles.Longqi => new(key, "龙启", 933, 934),
                MinReignTitles.Yonghe => new(key, "永和", 935, 935),
                MinReignTitles.Tongwen => new(key, "通文", 936, 939),
                MinReignTitles.Yonglong => new(key, "永隆", 939, 944),
                MinReignTitles.Tiande => new(key, "天德", 943, 945),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 马楚.
    /// </summary>
    public class SouthernChuInfo : BaseChineseDynastyInfo<SouthernChuReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernChuInfo"/> class.
        /// </summary>
        internal SouthernChuInfo()
            : base("马楚", "Ma Chu", "楚", 907, 951, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "마초");
            RegisterHistoriographicalDesignation("mn", "Ма Чу");
            RegisterHistoriographicalDesignation("th", "ฉู่ใต้");
            RegisterHistoriographicalDesignation("vi", "Mã Sở");
            RegisterHistoriographicalDesignation("ja", "馬楚");
            RegisterHistoriographicalDesignation("ru", "Ма Чу");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Chu;

        /// <inheritdoc />
        public override ReignTitleInfo<SouthernChuReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "保大" or "baoda" => SouthernChuReignTitles.Baoda,
                _ => throw CreateOutOfReignTitleException<SouthernChuReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SouthernChuReignTitles>? CreateReignTitle(SouthernChuReignTitles key)
        {
            return key switch
            {
                SouthernChuReignTitles.Baoda => new(key, "保大", 950, 951),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 南汉.
    /// </summary>
    public class SouthernHanInfo : BaseChineseDynastyInfo<SouthernHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernHanInfo"/> class.
        /// </summary>
        internal SouthernHanInfo()
            : base("南汉", "Southern Han", "汉", 917, 971, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "남한");
            RegisterHistoriographicalDesignation("mn", "Өмнөд Хань");
            RegisterHistoriographicalDesignation("th", "ฮั่นใต้");
            RegisterHistoriographicalDesignation("vi", "Nam Hán");
            RegisterHistoriographicalDesignation("ja", "南漢");
            RegisterHistoriographicalDesignation("ru", "Южная Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.SouthernHan;

        /// <inheritdoc />
        public override ReignTitleInfo<SouthernHanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "乾亨" or "qianheng" => SouthernHanReignTitles.Qianheng,
                "白龙" or "bailong" => SouthernHanReignTitles.Bailong,
                "大有" or "dayou" => SouthernHanReignTitles.Dayou,
                "光天" or "guangtian" => SouthernHanReignTitles.Guangtian,
                "应乾" or "yingqian" => SouthernHanReignTitles.Yingqian,
                "乾和" or "qianhe" => SouthernHanReignTitles.Qianhe,
                "大宝" or "dabao" => SouthernHanReignTitles.Dabao,
                _ => throw CreateOutOfReignTitleException<SouthernHanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SouthernHanReignTitles>? CreateReignTitle(SouthernHanReignTitles key)
        {
            return key switch
            {
                SouthernHanReignTitles.Qianheng => new(key, "乾亨", 917, 925),
                SouthernHanReignTitles.Bailong => new(key, "白龙", 925, 928),
                SouthernHanReignTitles.Dayou => new(key, "大有", 928, 942),
                SouthernHanReignTitles.Guangtian => new(key, "光天", 942, 943),
                SouthernHanReignTitles.Yingqian => new(key, "应乾", 943, 943),
                SouthernHanReignTitles.Qianhe => new(key, "乾和", 943, 958),
                SouthernHanReignTitles.Dabao => new(key, "大宝", 958, 971),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 荆南.
    /// </summary>
    public class JingnanInfo : BaseChineseDynastyInfo<JingnanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JingnanInfo"/> class.
        /// </summary>
        internal JingnanInfo()
            : base("荆南", "Jingnan", "南平", 924, 963, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "형남");
            RegisterHistoriographicalDesignation("mn", "Жиннан");
            RegisterHistoriographicalDesignation("th", "จิงหนาน");
            RegisterHistoriographicalDesignation("vi", "Kinh Nam");
            RegisterHistoriographicalDesignation("ja", "荊南");
            RegisterHistoriographicalDesignation("ru", "Цзиннань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Jingnan;

        /// <inheritdoc />
        public override ReignTitleInfo<JingnanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "乾贞" or "qianzhen" => JingnanReignTitles.Qianzhen,
                _ => throw CreateOutOfReignTitleException<JingnanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<JingnanReignTitles>? CreateReignTitle(JingnanReignTitles key)
        {
            return key switch
            {
                JingnanReignTitles.Qianzhen => new(key, "乾贞", 928, 929),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北汉.
    /// </summary>
    public class NorthernHanInfo : BaseChineseDynastyInfo<NorthernHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernHanInfo"/> class.
        /// </summary>
        internal NorthernHanInfo()
            : base("北汉", "Northern Han", "汉", 951, 979, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms])
        {
            RegisterHistoriographicalDesignation("ko", "북한");
            RegisterHistoriographicalDesignation("mn", "Умард Хань");
            RegisterHistoriographicalDesignation("th", "ฮั่นเหนือ");
            RegisterHistoriographicalDesignation("vi", "Bắc Hán");
            RegisterHistoriographicalDesignation("ja", "北漢");
            RegisterHistoriographicalDesignation("ru", "Северная Хань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernHan;

        /// <inheritdoc />
        public override ReignTitleInfo<NorthernHanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天会" or "tianhui" => NorthernHanReignTitles.Tianhui,
                "广运" or "guangyun" => NorthernHanReignTitles.Guangyun,
                _ => throw CreateOutOfReignTitleException<NorthernHanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NorthernHanReignTitles>? CreateReignTitle(NorthernHanReignTitles key)
        {
            return key switch
            {
                NorthernHanReignTitles.Tianhui => new(key, "天会", 957, 973),
                NorthernHanReignTitles.Guangyun => new(key, "广运", 974, 979),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北宋.
    /// </summary>
    public class NorthernSongInfo : BaseChineseDynastyInfo<NorthernSongReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernSongInfo"/> class.
        /// </summary>
        internal NorthernSongInfo()
            : base("北宋", "Northern Song", "宋", 960, 1127, [ImperialChinaPeriods.SongAndContemporaries])
        {
            RegisterHistoriographicalDesignation("ko", "북송");
            RegisterHistoriographicalDesignation("mn", "Умард Сүн");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ซ่งเหนือ");
            RegisterHistoriographicalDesignation("vi", "Bắc Tống");
            RegisterHistoriographicalDesignation("ja", "北宋");
            RegisterHistoriographicalDesignation("ru", "Северная Сун");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernSong;

        /// <inheritdoc />
        public override ReignTitleInfo<NorthernSongReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建隆" or "jianlong" => NorthernSongReignTitles.Jianlong,
                "乾德" or "qiande" => NorthernSongReignTitles.Qiande,
                "开宝" or "kaibao" => NorthernSongReignTitles.Kaibao,
                "太平兴国" or "taipingxingguo" => NorthernSongReignTitles.TaipingXingguo,
                "雍熙" or "yongxi" => NorthernSongReignTitles.Yongxi,
                "端拱" or "duangong" => NorthernSongReignTitles.Duangong,
                "淳化" or "chunhua" => NorthernSongReignTitles.Chunhua,
                "至道" or "zhidao" => NorthernSongReignTitles.Zhidao,
                "咸平" or "xianping" => NorthernSongReignTitles.Xianping,
                "景德" or "jingde" => NorthernSongReignTitles.Jingde,
                "大中祥符" or "dazhongxiangfu" => NorthernSongReignTitles.DazhongXiangfu,
                "天禧" or "tianxi" => NorthernSongReignTitles.Tianxi,
                "乾兴" or "qianxing" => NorthernSongReignTitles.Qianxing,
                "天圣" or "tiansheng" => NorthernSongReignTitles.Tiansheng,
                "明道" or "mingdao" => NorthernSongReignTitles.Mingdao,
                "景祐" or "jingyou" => NorthernSongReignTitles.Jingyou,
                "宝元" or "baoyuan" => NorthernSongReignTitles.Baoyuan,
                "康定" or "kangding" => NorthernSongReignTitles.Kangding,
                "庆历" or "qingli" => NorthernSongReignTitles.Qingli,
                "皇祐" or "huangyou" => NorthernSongReignTitles.Huangyou,
                "至和" or "zhihe" => NorthernSongReignTitles.Zhihe,
                "嘉祐" or "jiayou" => NorthernSongReignTitles.Jiayou,
                "治平" or "zhiping" => NorthernSongReignTitles.Zhiping,
                "熙宁" or "xining" => NorthernSongReignTitles.Xining,
                "元丰" or "yuanfeng" => NorthernSongReignTitles.Yuanfeng,
                "元祐" or "yuanyou" => NorthernSongReignTitles.Yuanyou,
                "绍圣" or "shaosheng" => NorthernSongReignTitles.Shaosheng,
                "元符" or "yuanfu" => NorthernSongReignTitles.Yuanfu,
                "建中靖国" or "jianzhongjingguo" => NorthernSongReignTitles.JianzhongJingguo,
                "崇宁" or "chongning" => NorthernSongReignTitles.Chongning,
                "大观" or "daguan" => NorthernSongReignTitles.Daguan,
                "政和" or "zhenghe" => NorthernSongReignTitles.Zhenghe,
                "重和" or "chonghe" => NorthernSongReignTitles.Chonghe,
                "宣和" or "xuanhe" => NorthernSongReignTitles.Xuanhe,
                "靖康" or "jingkang" => NorthernSongReignTitles.Jingkang,
                _ => throw CreateOutOfReignTitleException<NorthernSongReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NorthernSongReignTitles>? CreateReignTitle(NorthernSongReignTitles key)
        {
            return key switch
            {
                NorthernSongReignTitles.Jianlong => new(key, "建隆", 960, 963),
                NorthernSongReignTitles.Qiande => new(key, "乾德", 963, 968),
                NorthernSongReignTitles.Kaibao => new(key, "开宝", 968, 976),
                NorthernSongReignTitles.TaipingXingguo => new(key, "太平兴国", 976, 984),
                NorthernSongReignTitles.Yongxi => new(key, "雍熙", 984, 988),
                NorthernSongReignTitles.Duangong => new(key, "端拱", 988, 990),
                NorthernSongReignTitles.Chunhua => new(key, "淳化", 990, 995),
                NorthernSongReignTitles.Zhidao => new(key, "至道", 995, 997),
                NorthernSongReignTitles.Xianping => new(key, "咸平", 998, 1003),
                NorthernSongReignTitles.Jingde => new(key, "景德", 1004, 1007),
                NorthernSongReignTitles.DazhongXiangfu => new(key, "大中祥符", 1008, 1016),
                NorthernSongReignTitles.Tianxi => new(key, "天禧", 1017, 1021),
                NorthernSongReignTitles.Qianxing => new(key, "乾兴", 1022, 1022),
                NorthernSongReignTitles.Tiansheng => new(key, "天圣", 1023, 1032),
                NorthernSongReignTitles.Mingdao => new(key, "明道", 1032, 1033),
                NorthernSongReignTitles.Jingyou => new(key, "景祐", 1034, 1038),
                NorthernSongReignTitles.Baoyuan => new(key, "宝元", 1038, 1040),
                NorthernSongReignTitles.Kangding => new(key, "康定", 1040, 1041),
                NorthernSongReignTitles.Qingli => new(key, "庆历", 1041, 1048),
                NorthernSongReignTitles.Huangyou => new(key, "皇祐", 1049, 1054),
                NorthernSongReignTitles.Zhihe => new(key, "至和", 1054, 1056),
                NorthernSongReignTitles.Jiayou => new(key, "嘉祐", 1056, 1063),
                NorthernSongReignTitles.Zhiping => new(key, "治平", 1064, 1067),
                NorthernSongReignTitles.Xining => new(key, "熙宁", 1068, 1077),
                NorthernSongReignTitles.Yuanfeng => new(key, "元丰", 1078, 1085),
                NorthernSongReignTitles.Yuanyou => new(key, "元祐", 1086, 1094),
                NorthernSongReignTitles.Shaosheng => new(key, "绍圣", 1094, 1098),
                NorthernSongReignTitles.Yuanfu => new(key, "元符", 1098, 1100),
                NorthernSongReignTitles.JianzhongJingguo => new(key, "建中靖国", 1101, 1101),
                NorthernSongReignTitles.Chongning => new(key, "崇宁", 1102, 1106),
                NorthernSongReignTitles.Daguan => new(key, "大观", 1107, 1110),
                NorthernSongReignTitles.Zhenghe => new(key, "政和", 1111, 1118),
                NorthernSongReignTitles.Chonghe => new(key, "重和", 1118, 1119),
                NorthernSongReignTitles.Xuanhe => new(key, "宣和", 1119, 1125),
                NorthernSongReignTitles.Jingkang => new(key, "靖康", 1126, 1127),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 南宋.
    /// </summary>
    public class SouthernSongInfo : BaseChineseDynastyInfo<SouthernSongReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernSongInfo"/> class.
        /// </summary>
        internal SouthernSongInfo()
            : base("南宋", "Southern Song", "宋", 1127, 1279, [ImperialChinaPeriods.SongAndContemporaries])
        {
            RegisterHistoriographicalDesignation("ko", "남송");
            RegisterHistoriographicalDesignation("mn", "Өмнөд Сүн");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ซ่งใต้");
            RegisterHistoriographicalDesignation("vi", "Nam Tống");
            RegisterHistoriographicalDesignation("ja", "南宋");
            RegisterHistoriographicalDesignation("ru", "Южная Сун");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.SouthernSong;

        /// <inheritdoc />
        public override ReignTitleInfo<SouthernSongReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "建炎" or "jianyan" => SouthernSongReignTitles.Jianyan,
                "绍兴" or "shaoxing" => SouthernSongReignTitles.Shaoxing,
                "隆兴" or "longxing" => SouthernSongReignTitles.Longxing,
                "乾道" or "qiandao" => SouthernSongReignTitles.Qiandao,
                "淳熙" or "chunxi" => SouthernSongReignTitles.Chunxi,
                "绍熙" or "shaoxi" => SouthernSongReignTitles.Shaoxi,
                "庆元" or "qingyuan" => SouthernSongReignTitles.Qingyuan,
                "嘉泰" or "jiatai" => SouthernSongReignTitles.Jiatai,
                "开禧" or "kaixi" => SouthernSongReignTitles.Kaixi,
                "嘉定" or "jiading" => SouthernSongReignTitles.Jiading,
                "宝庆" or "baoqing" => SouthernSongReignTitles.Baoqing,
                "绍定" or "shaoding" => SouthernSongReignTitles.Shaoding,
                "端平" or "duanping" => SouthernSongReignTitles.Duanping,
                "嘉熙" or "jiaxi" => SouthernSongReignTitles.Jiaxi,
                "淳祐" or "chunyou" => SouthernSongReignTitles.Chunyou,
                "宝祐" or "baoyou" => SouthernSongReignTitles.Baoyou,
                "开庆" or "kaiqing" => SouthernSongReignTitles.Kaiqing,
                "景定" or "jingding" => SouthernSongReignTitles.Jingding,
                "咸淳" or "xianchun" => SouthernSongReignTitles.Xianchun,
                "德祐" or "deyou" => SouthernSongReignTitles.Deyou,
                "景炎" or "jingyan" => SouthernSongReignTitles.Jingyan,
                "祥兴" or "xiangxing" => SouthernSongReignTitles.Xiangxing,
                _ => throw CreateOutOfReignTitleException<SouthernSongReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<SouthernSongReignTitles>? CreateReignTitle(SouthernSongReignTitles key)
        {
            return key switch
            {
                SouthernSongReignTitles.Jianyan => new(key, "建炎", 1127, 1130),
                SouthernSongReignTitles.Shaoxing => new(key, "绍兴", 1131, 1162),
                SouthernSongReignTitles.Longxing => new(key, "隆兴", 1163, 1164),
                SouthernSongReignTitles.Qiandao => new(key, "乾道", 1165, 1173),
                SouthernSongReignTitles.Chunxi => new(key, "淳熙", 1174, 1189),
                SouthernSongReignTitles.Shaoxi => new(key, "绍熙", 1190, 1194),
                SouthernSongReignTitles.Qingyuan => new(key, "庆元", 1195, 1200),
                SouthernSongReignTitles.Jiatai => new(key, "嘉泰", 1201, 1204),
                SouthernSongReignTitles.Kaixi => new(key, "开禧", 1205, 1207),
                SouthernSongReignTitles.Jiading => new(key, "嘉定", 1208, 1224),
                SouthernSongReignTitles.Baoqing => new(key, "宝庆", 1225, 1227),
                SouthernSongReignTitles.Shaoding => new(key, "绍定", 1228, 1233),
                SouthernSongReignTitles.Duanping => new(key, "端平", 1234, 1236),
                SouthernSongReignTitles.Jiaxi => new(key, "嘉熙", 1237, 1240),
                SouthernSongReignTitles.Chunyou => new(key, "淳祐", 1241, 1252),
                SouthernSongReignTitles.Baoyou => new(key, "宝祐", 1253, 1258),
                SouthernSongReignTitles.Kaiqing => new(key, "开庆", 1259, 1259),
                SouthernSongReignTitles.Jingding => new(key, "景定", 1260, 1264),
                SouthernSongReignTitles.Xianchun => new(key, "咸淳", 1265, 1274),
                SouthernSongReignTitles.Deyou => new(key, "德祐", 1275, 1276),
                SouthernSongReignTitles.Jingyan => new(key, "景炎", 1276, 1278),
                SouthernSongReignTitles.Xiangxing => new(key, "祥兴", 1278, 1279),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 辽.
    /// </summary>
    public class LiaoInfo : BaseChineseDynastyInfo<LiaoReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LiaoInfo"/> class.
        /// </summary>
        internal LiaoInfo()
            : base("辽", "Liao", "辽", 916, 1125, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms, ImperialChinaPeriods.SongAndContemporaries])
        {
            RegisterHistoriographicalDesignation("ko", "요나라");
            RegisterHistoriographicalDesignation("mn", "Хятан улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เหลียว");
            RegisterHistoriographicalDesignation("vi", "Nhà Liêu");
            RegisterHistoriographicalDesignation("ja", "遼");
            RegisterHistoriographicalDesignation("ru", "Ляо");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Liao;

        /// <inheritdoc />
        public override ReignTitleInfo<LiaoReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "神册" or "shence" => LiaoReignTitles.Shence,
                "天赞" or "tianzan" => LiaoReignTitles.Tianzan,
                "天显" or "tianxian" => LiaoReignTitles.Tianxian,
                "会同" or "huitong" => LiaoReignTitles.Huitong,
                "大同" or "datong" => LiaoReignTitles.Datong,
                "天禄" or "tianlu" => LiaoReignTitles.Tianlu,
                "应历" or "yingli" => LiaoReignTitles.Yingli,
                "保宁" or "baoning" => LiaoReignTitles.Baoning,
                "乾亨" or "qianheng" => LiaoReignTitles.Qianheng,
                "统和" or "tonghe" => LiaoReignTitles.Tonghe,
                "开泰" or "kaitai" => LiaoReignTitles.Kaitai,
                "太平" or "taiping" => LiaoReignTitles.Taiping,
                "景福" or "jingfu" => LiaoReignTitles.Jingfu,
                "重熙" or "chongxi" => LiaoReignTitles.Chongxi,
                "清宁" or "qingning" => LiaoReignTitles.Qingning,
                "咸雍" or "xianyong" => LiaoReignTitles.Xianyong,
                "大康" or "dakang" => LiaoReignTitles.Dakang,
                "大安" or "daan" => LiaoReignTitles.Daan,
                "寿昌" or "shouchang" => LiaoReignTitles.Shouchang,
                "乾统" or "qiantong" => LiaoReignTitles.Qiantong,
                "天庆" or "tianqing" => LiaoReignTitles.Tianqing,
                "保大" or "baoda" => LiaoReignTitles.Baoda,
                _ => throw CreateOutOfReignTitleException<LiaoReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LiaoReignTitles>? CreateReignTitle(LiaoReignTitles key)
        {
            return key switch
            {
                LiaoReignTitles.Shence => new(key, "神册", 916, 921),
                LiaoReignTitles.Tianzan => new(key, "天赞", 922, 925),
                LiaoReignTitles.Tianxian => new(key, "天显", 926, 937),
                LiaoReignTitles.Huitong => new(key, "会同", 938, 946),
                LiaoReignTitles.Datong => new(key, "大同", 947, 947),
                LiaoReignTitles.Tianlu => new(key, "天禄", 947, 950),
                LiaoReignTitles.Yingli => new(key, "应历", 951, 968),
                LiaoReignTitles.Baoning => new(key, "保宁", 969, 978),
                LiaoReignTitles.Qianheng => new(key, "乾亨", 979, 982),
                LiaoReignTitles.Tonghe => new(key, "统和", 983, 1011),
                LiaoReignTitles.Kaitai => new(key, "开泰", 1012, 1021),
                LiaoReignTitles.Taiping => new(key, "太平", 1021, 1030),
                LiaoReignTitles.Jingfu => new(key, "景福", 1031, 1032),
                LiaoReignTitles.Chongxi => new(key, "重熙", 1032, 1055),
                LiaoReignTitles.Qingning => new(key, "清宁", 1055, 1064),
                LiaoReignTitles.Xianyong => new(key, "咸雍", 1065, 1074),
                LiaoReignTitles.Dakang => new(key, "大康", 1075, 1084),
                LiaoReignTitles.Daan => new(key, "大安", 1085, 1094),
                LiaoReignTitles.Shouchang => new(key, "寿昌", 1095, 1101),
                LiaoReignTitles.Qiantong => new(key, "乾统", 1101, 1110),
                LiaoReignTitles.Tianqing => new(key, "天庆", 1111, 1120),
                LiaoReignTitles.Baoda => new(key, "保大", 1121, 1125),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 西辽.
    /// </summary>
    public class WesternLiaoInfo : BaseChineseDynastyInfo<WesternLiaoReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternLiaoInfo"/> class.
        /// </summary>
        internal WesternLiaoInfo()
            : base("西辽", "Western Liao", "辽", 1124, 1218, [ImperialChinaPeriods.SongAndContemporaries])
        {
            RegisterHistoriographicalDesignation("ko", "서요");
            RegisterHistoriographicalDesignation("mn", "Баруун Ляо");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เหลียวตะวันตก");
            RegisterHistoriographicalDesignation("vi", "Tây Liêu");
            RegisterHistoriographicalDesignation("ja", "西遼");
            RegisterHistoriographicalDesignation("ru", "Западное Ляо");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WesternLiao;

        /// <inheritdoc />
        public override ReignTitleInfo<WesternLiaoReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "延庆" or "yanqing" or "yanching" => WesternLiaoReignTitles.Yanching,
                "康国" or "kangguo" => WesternLiaoReignTitles.Kangguo,
                "咸清" or "xianqing" => WesternLiaoReignTitles.Xianqing,
                "绍兴" or "shaoxing" => WesternLiaoReignTitles.Shaoxing,
                "崇福" or "chongfu" => WesternLiaoReignTitles.Chongfu,
                "天禧" or "tianxi" => WesternLiaoReignTitles.Tianxi,
                _ => throw CreateOutOfReignTitleException<WesternLiaoReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WesternLiaoReignTitles>? CreateReignTitle(WesternLiaoReignTitles key)
        {
            return key switch
            {
                WesternLiaoReignTitles.Yanching => new(key, "延庆", 1124, 1133),
                WesternLiaoReignTitles.Kangguo => new(key, "康国", 1134, 1143),
                WesternLiaoReignTitles.Xianqing => new(key, "咸清", 1144, 1150),
                WesternLiaoReignTitles.Shaoxing => new(key, "绍兴", 1151, 1163),
                WesternLiaoReignTitles.Chongfu => new(key, "崇福", 1164, 1177),
                WesternLiaoReignTitles.Tianxi => new(key, "天禧", 1178, 1211),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 西夏.
    /// </summary>
    public class WesternXiaInfo : BaseChineseDynastyInfo<WesternXiaReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternXiaInfo"/> class.
        /// </summary>
        internal WesternXiaInfo()
            : base("西夏", "Western Xia", "夏", 1038, 1227, [ImperialChinaPeriods.SongAndContemporaries])
        {
            RegisterHistoriographicalDesignation("ko", "서하");
            RegisterHistoriographicalDesignation("mn", "Тангуд улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์เซี่ยตะวันตก");
            RegisterHistoriographicalDesignation("vi", "Tây Hạ");
            RegisterHistoriographicalDesignation("ja", "西夏");
            RegisterHistoriographicalDesignation("ru", "Западная Ся");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.WesternXia;

        /// <inheritdoc />
        public override ReignTitleInfo<WesternXiaReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "显道" or "xiandao" => WesternXiaReignTitles.Xiandao,
                "开运" or "kaiyun" => WesternXiaReignTitles.Kaiyun,
                "广运" or "guangyun" => WesternXiaReignTitles.Guangyun,
                "大庆" or "daqing" or "daqinglater" => WesternXiaReignTitles.DaqingLater,
                "天授礼法延祚" or "tianshoulifayanzuo" => WesternXiaReignTitles.TianshouLifayanzuo,
                "延嗣宁国" or "yansiningguo" => WesternXiaReignTitles.Yansiningguo,
                "天祐垂圣" or "tianyouchuisheng" => WesternXiaReignTitles.TianyouChuisheng,
                "福圣承道" or "fushengchengdao" => WesternXiaReignTitles.FushengChengdao,
                "奲都" or "chaduo" => WesternXiaReignTitles.Chaduo,
                "拱化" or "gonghua" => WesternXiaReignTitles.Gonghua,
                "乾道" or "qiandao" => WesternXiaReignTitles.Qiandao,
                "天赐礼盛国庆" or "tiancilishengguoqing" => WesternXiaReignTitles.TianciLishengGuoqing,
                "大安" or "daan" => WesternXiaReignTitles.Daan,
                "天安礼定" or "tiananliding" => WesternXiaReignTitles.TiananLiding,
                "天仪治平" or "tianyizhiping" => WesternXiaReignTitles.TianyiZhiping,
                "天祐民安" or "tianyouminan" => WesternXiaReignTitles.TianyouMinan,
                "永安" or "yongan" => WesternXiaReignTitles.Yongan,
                "贞观" or "zhenguan" or "zhengguan" => WesternXiaReignTitles.Zhengguan,
                "雍宁" or "yongning" => WesternXiaReignTitles.Yongning,
                "元德" or "yuande" => WesternXiaReignTitles.Yuande,
                "正德" or "zhengde" => WesternXiaReignTitles.Zhengde,
                "大德" or "dade" => WesternXiaReignTitles.Dade,
                "人庆" or "renqing" => WesternXiaReignTitles.Renqing,
                "天盛" or "tiansheng" => WesternXiaReignTitles.Tiansheng,
                "乾祐" or "qianyou" => WesternXiaReignTitles.Qianyou,
                "天庆" or "tianqing" => WesternXiaReignTitles.Tianqing,
                "皇建" or "huangjian" => WesternXiaReignTitles.Huangjian,
                "光定" or "guangding" => WesternXiaReignTitles.Guangding,
                "乾定" or "qianding" => WesternXiaReignTitles.Qianding,
                "宝义" or "baoyi" => WesternXiaReignTitles.Baoyi,
                _ => throw CreateOutOfReignTitleException<WesternXiaReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<WesternXiaReignTitles>? CreateReignTitle(WesternXiaReignTitles key)
        {
            return key switch
            {
                WesternXiaReignTitles.Xiandao => new(key, "显道", 1032, 1034),
                WesternXiaReignTitles.Kaiyun => new(key, "开运", 1034, 1036),
                WesternXiaReignTitles.Guangyun => new(key, "广运", 1036, 1038),
                WesternXiaReignTitles.Daqing => new(key, "大庆", 1038, 1038),
                WesternXiaReignTitles.TianshouLifayanzuo => new(key, "天授礼法延祚", 1038, 1048),
                WesternXiaReignTitles.Yansiningguo => new(key, "延嗣宁国", 1049, 1049),
                WesternXiaReignTitles.TianyouChuisheng => new(key, "天祐垂圣", 1050, 1052),
                WesternXiaReignTitles.FushengChengdao => new(key, "福圣承道", 1053, 1056),
                WesternXiaReignTitles.Chaduo => new(key, "奲都", 1057, 1062),
                WesternXiaReignTitles.Gonghua => new(key, "拱化", 1063, 1067),
                WesternXiaReignTitles.Qiandao => new(key, "乾道", 1068, 1070),
                WesternXiaReignTitles.TianciLishengGuoqing => new(key, "天赐礼盛国庆", 1071, 1075),
                WesternXiaReignTitles.Daan => new(key, "大安", 1076, 1085),
                WesternXiaReignTitles.TiananLiding => new(key, "天安礼定", 1086, 1086),
                WesternXiaReignTitles.TianyiZhiping => new(key, "天仪治平", 1086, 1089),
                WesternXiaReignTitles.TianyouMinan => new(key, "天祐民安", 1090, 1097),
                WesternXiaReignTitles.Yongan => new(key, "永安", 1098, 1100),
                WesternXiaReignTitles.Zhengguan => new(key, "贞观", 1101, 1113),
                WesternXiaReignTitles.Yongning => new(key, "雍宁", 1114, 1118),
                WesternXiaReignTitles.Yuande => new(key, "元德", 1119, 1127),
                WesternXiaReignTitles.Zhengde => new(key, "正德", 1127, 1134),
                WesternXiaReignTitles.Dade => new(key, "大德", 1135, 1139),
                WesternXiaReignTitles.DaqingLater => new(key, "大庆", 1140, 1143),
                WesternXiaReignTitles.Renqing => new(key, "人庆", 1144, 1148),
                WesternXiaReignTitles.Tiansheng => new(key, "天盛", 1149, 1169),
                WesternXiaReignTitles.Qianyou => new(key, "乾祐", 1170, 1193),
                WesternXiaReignTitles.Tianqing => new(key, "天庆", 1194, 1205),
                WesternXiaReignTitles.Huangjian => new(key, "皇建", 1210, 1211),
                WesternXiaReignTitles.Guangding => new(key, "光定", 1211, 1222),
                WesternXiaReignTitles.Qianding => new(key, "乾定", 1223, 1226),
                WesternXiaReignTitles.Baoyi => new(key, "宝义", 1226, 1227),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 金.
    /// </summary>
    public class JinInfo : BaseChineseDynastyInfo<JinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JinInfo"/> class.
        /// </summary>
        internal JinInfo()
            : base("金", "Jin", "金", 1115, 1234, [ImperialChinaPeriods.SongAndContemporaries])
        {
            RegisterHistoriographicalDesignation("ko", "금나라");
            RegisterHistoriographicalDesignation("mn", "Алтан улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์จิน");
            RegisterHistoriographicalDesignation("vi", "Nhà Kim");
            RegisterHistoriographicalDesignation("ja", "金");
            RegisterHistoriographicalDesignation("ru", "Цзинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Jin;

        /// <inheritdoc />
        public override ReignTitleInfo<JinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "收国" or "shouguo" => JinReignTitles.Shouguo,
                "天辅" or "tianfu" => JinReignTitles.Tianfu,
                "天会" or "tianhui" => JinReignTitles.Tianhui,
                "天眷" or "tianjuan" => JinReignTitles.Tianjuan,
                "皇统" or "huangtong" => JinReignTitles.Huangtong,
                "天德" or "tiande" => JinReignTitles.Tiande,
                "贞元" or "zhenyuan" => JinReignTitles.Zhenyuan,
                "正隆" or "zhenglong" => JinReignTitles.Zhenglong,
                "大定" or "dading" => JinReignTitles.Dading,
                "明昌" or "mingchang" => JinReignTitles.Mingchang,
                "承安" or "chengan" => JinReignTitles.Chengan,
                "泰和" or "taihe" => JinReignTitles.Taihe,
                "大安" or "daan" => JinReignTitles.Daan,
                "崇庆" or "chongqing" => JinReignTitles.Chongqing,
                "至宁" or "zhining" => JinReignTitles.Zhining,
                "贞祐" or "zhenyou" => JinReignTitles.Zhenyou,
                "兴定" or "xingding" => JinReignTitles.Xingding,
                "元光" or "yuanguang" => JinReignTitles.Yuanguang,
                "正大" or "zhengda" => JinReignTitles.Zhengda,
                "开兴" or "kaixing" => JinReignTitles.Kaixing,
                "天兴" or "tianxing" => JinReignTitles.Tianxing,
                _ => throw CreateOutOfReignTitleException<JinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<JinReignTitles>? CreateReignTitle(JinReignTitles key)
        {
            return key switch
            {
                JinReignTitles.Shouguo => new(key, "收国", 1115, 1118),
                JinReignTitles.Tianfu => new(key, "天辅", 1117, 1123),
                JinReignTitles.Tianhui => new(key, "天会", 1123, 1137),
                JinReignTitles.Tianjuan => new(key, "天眷", 1138, 1140),
                JinReignTitles.Huangtong => new(key, "皇统", 1141, 1149),
                JinReignTitles.Tiande => new(key, "天德", 1149, 1153),
                JinReignTitles.Zhenyuan => new(key, "贞元", 1153, 1156),
                JinReignTitles.Zhenglong => new(key, "正隆", 1156, 1161),
                JinReignTitles.Dading => new(key, "大定", 1161, 1189),
                JinReignTitles.Mingchang => new(key, "明昌", 1190, 1196),
                JinReignTitles.Chengan => new(key, "承安", 1196, 1200),
                JinReignTitles.Taihe => new(key, "泰和", 1201, 1208),
                JinReignTitles.Daan => new(key, "大安", 1209, 1211),
                JinReignTitles.Chongqing => new(key, "崇庆", 1212, 1213),
                JinReignTitles.Zhining => new(key, "至宁", 1213, 1213),
                JinReignTitles.Zhenyou => new(key, "贞祐", 1213, 1217),
                JinReignTitles.Xingding => new(key, "兴定", 1217, 1222),
                JinReignTitles.Yuanguang => new(key, "元光", 1222, 1223),
                JinReignTitles.Zhengda => new(key, "正大", 1224, 1232),
                JinReignTitles.Kaixing => new(key, "开兴", 1232, 1232),
                JinReignTitles.Tianxing => new(key, "天兴", 1232, 1234),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 元.
    /// </summary>
    public class YuanInfo : BaseChineseDynastyInfo<YuanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="YuanInfo"/> class.
        /// </summary>
        internal YuanInfo()
            : base("元", "Yuan", "大元", 1271, 1368, [ImperialChinaPeriods.Yuan])
        {
            RegisterHistoriographicalDesignation("ko", "원나라");
            RegisterHistoriographicalDesignation("mn", HistoriographicalDesignationMongolianCyrillic);
            RegisterHistoriographicalDesignation("th", "ราชวงศ์หยวน");
            RegisterHistoriographicalDesignation("vi", "Nhà Nguyên");
            RegisterHistoriographicalDesignation("ja", "元");
            RegisterHistoriographicalDesignation("ru", "Юань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Yuan;

        /// <inheritdoc />
        public override string HistoriographicalDesignation
        {
            get
            {
                var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
                return lang switch
                {
                    "mn" => HistoriographicalDesignationMongolianCyrillic,
                    "fa" => HistoriographicalDesignationPersian,
                    _ => base.HistoriographicalDesignation,
                };
            }
        }

        /// <summary>
        /// Gets the official state or dynasty name in English.
        /// </summary>
        public string OfficialNameEnglish { get; } = "Dai Ön Yeke Mongγol Ulus";

        /// <summary>
        /// Gets the official state or dynasty name in Mongolian Cyrillic.
        /// </summary>
        public string OfficialNameMongolianCyrillic { get; } = "Дай Өн Их Монгол Улс";

        /// <summary>
        /// Gets the Mongolian Cyrillic historiographical designation.
        /// </summary>
        public string HistoriographicalDesignationMongolianCyrillic { get; } = "Их Юань улс";

        /// <summary>
        /// Gets the Persian historiographical designation.
        /// </summary>
        public string HistoriographicalDesignationPersian { get; } = "دودمان یوآن";

        /// <inheritdoc />
        public override ReignTitleInfo<YuanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "中统" or "zhongtong" => YuanReignTitles.Zhongtong,
                "至元" or "zhiyuan" or "zhiyuanhuizong" => YuanReignTitles.ZhiyuanHuizong,
                "元贞" or "yuanzhen" => YuanReignTitles.Yuanzhen,
                "大德" or "dade" => YuanReignTitles.Dade,
                "至大" or "zhida" => YuanReignTitles.Zhida,
                "皇庆" or "huangqing" => YuanReignTitles.Huangqing,
                "延祐" or "yanyou" => YuanReignTitles.Yanyou,
                "至治" or "zhizhi" => YuanReignTitles.Zhizhi,
                "泰定" or "taiding" => YuanReignTitles.Taiding,
                "致和" or "zhihe" => YuanReignTitles.Zhihe,
                "天顺" or "tianshun" => YuanReignTitles.Tianshun,
                "天历" or "tianli" => YuanReignTitles.Tianli,
                "至顺" or "zhishun" => YuanReignTitles.Zhishun,
                "元统" or "yuantong" => YuanReignTitles.Yuantong,
                "至正" or "zhizheng" => YuanReignTitles.Zhizheng,
                "宣光" or "xuanguang" => YuanReignTitles.Xuanguang,
                "天元" or "tianyuan" => YuanReignTitles.Tianyuan,
                _ => throw CreateOutOfReignTitleException<YuanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<YuanReignTitles>? CreateReignTitle(YuanReignTitles key)
        {
            return key switch
            {
                YuanReignTitles.Zhongtong => new(key, "中统", 1260, 1264),
                YuanReignTitles.Zhiyuan => new(key, "至元", 1264, 1294),
                YuanReignTitles.Yuanzhen => new(key, "元贞", 1295, 1297),
                YuanReignTitles.Dade => new(key, "大德", 1297, 1307),
                YuanReignTitles.Zhida => new(key, "至大", 1308, 1311),
                YuanReignTitles.Huangqing => new(key, "皇庆", 1312, 1313),
                YuanReignTitles.Yanyou => new(key, "延祐", 1314, 1320),
                YuanReignTitles.Zhizhi => new(key, "至治", 1321, 1323),
                YuanReignTitles.Taiding => new(key, "泰定", 1324, 1328),
                YuanReignTitles.Zhihe => new(key, "致和", 1328, 1328),
                YuanReignTitles.Tianshun => new(key, "天顺", 1328, 1328),
                YuanReignTitles.Tianli => new(key, "天历", 1328, 1330),
                YuanReignTitles.Zhishun => new(key, "至顺", 1330, 1333),
                YuanReignTitles.Yuantong => new(key, "元统", 1333, 1335),
                YuanReignTitles.ZhiyuanHuizong => new(key, "至元", 1335, 1340),
                YuanReignTitles.Zhizheng => new(key, "至正", 1341, 1370),
                YuanReignTitles.Xuanguang => new(key, "宣光", 1371, 1378),
                YuanReignTitles.Tianyuan => new(key, "天元", 1379, 1388),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北元.
    /// </summary>
    public class NorthernYuanInfo : BaseChineseDynastyInfo<YuanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NorthernYuanInfo"/> class.
        /// </summary>
        internal NorthernYuanInfo()
            : base("北元", "Northern Yuan", "元", 1368, 1635, [ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing])
        {
            RegisterHistoriographicalDesignation("ko", "북원");
            RegisterHistoriographicalDesignation("mn", HistoriographicalDesignationMongolianCyrillic);
            RegisterHistoriographicalDesignation("th", "ราชวงศ์หยวนเหนือ");
            RegisterHistoriographicalDesignation("vi", "Bắc Nguyên");
            RegisterHistoriographicalDesignation("ja", "北元");
            RegisterHistoriographicalDesignation("ru", "Северная Юань");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.NorthernYuan;

        /// <summary>
        /// Gets the Mongolian Cyrillic historiographical designation.
        /// </summary>
        public string HistoriographicalDesignationMongolianCyrillic { get; } = "Умард Юань";

        /// <inheritdoc />
        public override ReignTitleInfo<YuanReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "中统" or "zhongtong" => YuanReignTitles.Zhongtong,
                "至元" or "zhiyuan" or "zhiyuanhuizong" => YuanReignTitles.ZhiyuanHuizong,
                "元贞" or "yuanzhen" => YuanReignTitles.Yuanzhen,
                "大德" or "dade" => YuanReignTitles.Dade,
                "至大" or "zhida" => YuanReignTitles.Zhida,
                "皇庆" or "huangqing" => YuanReignTitles.Huangqing,
                "延祐" or "yanyou" => YuanReignTitles.Yanyou,
                "至治" or "zhizhi" => YuanReignTitles.Zhizhi,
                "泰定" or "taiding" => YuanReignTitles.Taiding,
                "致和" or "zhihe" => YuanReignTitles.Zhihe,
                "天顺" or "tianshun" => YuanReignTitles.Tianshun,
                "天历" or "tianli" => YuanReignTitles.Tianli,
                "至顺" or "zhishun" => YuanReignTitles.Zhishun,
                "元统" or "yuantong" => YuanReignTitles.Yuantong,
                "至正" or "zhizheng" => YuanReignTitles.Zhizheng,
                "宣光" or "xuanguang" => YuanReignTitles.Xuanguang,
                "天元" or "tianyuan" => YuanReignTitles.Tianyuan,
                _ => throw CreateOutOfReignTitleException<YuanReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<YuanReignTitles>? CreateReignTitle(YuanReignTitles key)
        {
            return key switch
            {
                YuanReignTitles.Zhongtong => new(key, "中统", 1260, 1264),
                YuanReignTitles.Zhiyuan => new(key, "至元", 1264, 1294),
                YuanReignTitles.Yuanzhen => new(key, "元贞", 1295, 1297),
                YuanReignTitles.Dade => new(key, "大德", 1297, 1307),
                YuanReignTitles.Zhida => new(key, "至大", 1308, 1311),
                YuanReignTitles.Huangqing => new(key, "皇庆", 1312, 1313),
                YuanReignTitles.Yanyou => new(key, "延祐", 1314, 1320),
                YuanReignTitles.Zhizhi => new(key, "至治", 1321, 1323),
                YuanReignTitles.Taiding => new(key, "泰定", 1324, 1328),
                YuanReignTitles.Zhihe => new(key, "致和", 1328, 1328),
                YuanReignTitles.Tianshun => new(key, "天顺", 1328, 1328),
                YuanReignTitles.Tianli => new(key, "天历", 1328, 1330),
                YuanReignTitles.Zhishun => new(key, "至顺", 1330, 1333),
                YuanReignTitles.Yuantong => new(key, "元统", 1333, 1335),
                YuanReignTitles.ZhiyuanHuizong => new(key, "至元", 1335, 1340),
                YuanReignTitles.Zhizheng => new(key, "至正", 1341, 1370),
                YuanReignTitles.Xuanguang => new(key, "宣光", 1371, 1378),
                YuanReignTitles.Tianyuan => new(key, "天元", 1379, 1388),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 明.
    /// </summary>
    public class MingInfo : BaseChineseDynastyInfo<MingReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MingInfo"/> class.
        /// </summary>
        internal MingInfo()
            : base("明", "Ming", "大明", 1368, 1644, [ImperialChinaPeriods.Ming])
        {
            RegisterHistoriographicalDesignation("ko", "명나라");
            RegisterHistoriographicalDesignation("mn", "Мин улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์หมิง");
            RegisterHistoriographicalDesignation("vi", "Nhà Minh");
            RegisterHistoriographicalDesignation("ja", "明");
            RegisterHistoriographicalDesignation("ru", "Мин");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Ming;

        /// <inheritdoc />
        public override ReignTitleInfo<MingReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "洪武" or "hongwu" => MingReignTitles.Hongwu,
                "建文" or "jianwen" => MingReignTitles.Jianwen,
                "永乐" or "yongle" => MingReignTitles.Yongle,
                "洪熙" or "hongxi" => MingReignTitles.Hongxi,
                "宣德" or "xuande" => MingReignTitles.Xuande,
                "正统" or "zhengtong" => MingReignTitles.Zhengtong,
                "景泰" or "jingtai" => MingReignTitles.Jingtai,
                "天顺" or "tianshun" => MingReignTitles.Tianshun,
                "成化" or "chenghua" => MingReignTitles.Chenghua,
                "弘治" or "hongzhi" => MingReignTitles.Hongzhi,
                "正德" or "zhengde" => MingReignTitles.Zhengde,
                "嘉靖" or "jiajing" => MingReignTitles.Jiajing,
                "隆庆" or "longqing" => MingReignTitles.Longqing,
                "万历" or "wanli" => MingReignTitles.Wanli,
                "泰昌" or "taichang" => MingReignTitles.Taichang,
                "天启" or "tianqi" => MingReignTitles.Tianqi,
                "崇祯" or "chongzhen" => MingReignTitles.Chongzhen,
                _ => throw CreateOutOfReignTitleException<MingReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<MingReignTitles>? CreateReignTitle(MingReignTitles key)
            => key switch
            {
                MingReignTitles.Hongwu => new(key, "洪武", 1368, 1398),
                MingReignTitles.Jianwen => new(key, "建文", 1399, 1402),
                MingReignTitles.Yongle => new(key, "永乐", 1403, 1424),
                MingReignTitles.Hongxi => new(key, "洪熙", 1425, 1425),
                MingReignTitles.Xuande => new(key, "宣德", 1426, 1435),
                MingReignTitles.Zhengtong => new(key, "正统", 1436, 1449),
                MingReignTitles.Jingtai => new(key, "景泰", 1450, 1457),
                MingReignTitles.Tianshun => new(key, "天顺", 1457, 1464),
                MingReignTitles.Chenghua => new(key, "成化", 1465, 1487),
                MingReignTitles.Hongzhi => new(key, "弘治", 1488, 1505),
                MingReignTitles.Zhengde => new(key, "正德", 1506, 1521),
                MingReignTitles.Jiajing => new(key, "嘉靖", 1522, 1566),
                MingReignTitles.Longqing => new(key, "隆庆", 1567, 1572),
                MingReignTitles.Wanli => new(key, "万历", 1573, 1620),
                MingReignTitles.Taichang => new(key, "泰昌", 1620, 1620),
                MingReignTitles.Tianqi => new(key, "天启", 1621, 1627),
                MingReignTitles.Chongzhen => new(key, "崇祯", 1628, 1644),
                _ => null
            };
    }

    /// <summary>
    /// Provides reign-title and historical information for 后金.
    /// </summary>
    public class LaterJinInfo : BaseManchuDynastyInfo<LaterJinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterJinInfo"/> class.
        /// </summary>
        internal LaterJinInfo()
            : base("后金", "Later Jin (Jurchen)", "金", "ᠠᡳᠰᡳᠨ ᡤᡠᡵᡠᠨ", 1616, 1636, [ImperialChinaPeriods.Qing])
        {
            RegisterHistoriographicalDesignation("ko", "후금");
            RegisterHistoriographicalDesignation("mn", "Хожуу Алтан улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์จินยุคหลัง");
            RegisterHistoriographicalDesignation("vi", "Hậu Kim");
            RegisterHistoriographicalDesignation("ja", "後金");
            RegisterHistoriographicalDesignation("ru", "Поздняя Цзинь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.LaterJin;

        /// <inheritdoc />
        public override ReignTitleInfo<LaterJinReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "天命" or "tianming" => LaterJinReignTitles.Tianming,
                "天聪" or "tiancong" or "tiangcong" => LaterJinReignTitles.Tiangcong,
                _ => throw CreateOutOfReignTitleException<LaterJinReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterJinReignTitles>? CreateReignTitle(LaterJinReignTitles key)
        {
            return key switch
            {
                LaterJinReignTitles.Tianming => new(key, "天命", 1616, 1626),
                LaterJinReignTitles.Tiangcong => new(key, "天聪", 1627, 1636),
                _ => null
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 清.
    /// </summary>
    public class QingInfo : BaseManchuDynastyInfo<QingReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QingInfo"/> class.
        /// </summary>
        internal QingInfo()
            : base("清", "Qing", "大清", "ᡩᠠᡳᠴᡳᠩ ᡤᡠᡵᡠᠨ", 1636, 1912, [ImperialChinaPeriods.Qing])
        {
            RegisterHistoriographicalDesignation("ko", "청나라");
            RegisterHistoriographicalDesignation("mn", "Чин улс");
            RegisterHistoriographicalDesignation("th", "ราชวงศ์ชิง");
            RegisterHistoriographicalDesignation("vi", "Nhà Thanh");
            RegisterHistoriographicalDesignation("ja", "清");
            RegisterHistoriographicalDesignation("ru", "Цин");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Qing;

        /// <inheritdoc />
        public override ReignTitleInfo<QingReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "崇德" or "chongde" => QingReignTitles.Chongde,
                "顺治" or "shunzhi" => QingReignTitles.Shunzhi,
                "康熙" or "kangxi" => QingReignTitles.Kangxi,
                "雍正" or "yongzheng" => QingReignTitles.Yongzheng,
                "乾隆" or "qianlong" => QingReignTitles.Qianlong,
                "嘉庆" or "jiaqing" => QingReignTitles.Jiaqing,
                "道光" or "daoguang" => QingReignTitles.Daoguang,
                "咸丰" or "xianfeng" => QingReignTitles.Xianfeng,
                "同治" or "tongzhi" => QingReignTitles.Tongzhi,
                "光绪" or "guangxu" => QingReignTitles.Guangxu,
                "宣统" or "xuantong" => QingReignTitles.Xuantong,
                _ => throw CreateOutOfReignTitleException<QingReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<QingReignTitles>? CreateReignTitle(QingReignTitles key)
            => key switch
            {
                QingReignTitles.Chongde => new(key, "崇德", 1636, 1643),
                QingReignTitles.Shunzhi => new(key, "顺治", 1644, 1661),
                QingReignTitles.Kangxi => new(key, "康熙", 1662, 1722),
                QingReignTitles.Yongzheng => new(key, "雍正", 1723, 1735),
                QingReignTitles.Qianlong => new(key, "乾隆", 1736, 1795),
                QingReignTitles.Jiaqing => new(key, "嘉庆", 1796, 1820),
                QingReignTitles.Daoguang => new(key, "道光", 1821, 1850),
                QingReignTitles.Xianfeng => new(key, "咸丰", 1851, 1861),
                QingReignTitles.Tongzhi => new(key, "同治", 1862, 1874),
                QingReignTitles.Guangxu => new(key, "光绪", 1875, 1908),
                QingReignTitles.Xuantong => new(key, "宣统", 1909, 1911),
                _ => null
            };
    }

    /// <summary>
    /// Provides reign-title and historical information for 洪宪.
    /// </summary>
    public class HongxianInfo : BaseChineseDynastyInfo<HongxianReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HongxianInfo"/> class.
        /// </summary>
        internal HongxianInfo()
            : base("洪宪", "Hongxian", "中华帝国", 1915, 1916, [PostImperialChinaPeriods.Republican])
        {
            RegisterHistoriographicalDesignation("ko", "홍헌제제");
            RegisterHistoriographicalDesignation("mn", "Хунсяний эзэнт улс");
            RegisterHistoriographicalDesignation("th", "จักรวรรดิหงเซี่ยน");
            RegisterHistoriographicalDesignation("vi", "Hồng Hiến Đế chế");
            RegisterHistoriographicalDesignation("ja", "洪憲帝制");
            RegisterHistoriographicalDesignation("ru", "Империя Хунсянь");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Hongxian;

        /// <inheritdoc />
        public override ReignTitleInfo<HongxianReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "洪宪" or "hongxian" => HongxianReignTitles.Hongxian,
                _ => throw CreateOutOfReignTitleException<HongxianReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<HongxianReignTitles>? CreateReignTitle(HongxianReignTitles key)
        {
            return key switch
            {
                HongxianReignTitles.Hongxian => new(key, "洪宪", 1915, 1916),
                _ => null
            };
        }
    }


    /// <summary>
    /// Provides reign-title and historical information for 满洲国.
    /// </summary>
    public class ManchukuoInfo : BaseManchuDynastyInfo<ManchukuoReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ManchukuoInfo"/> class.
        /// </summary>
        internal ManchukuoInfo()
            : base("伪满洲国", "Manchukuo", "满洲国", "ᠮᠠᠨᠵᡠ ᡤᡠᡵᡠ", 1932, 1945, [PostImperialChinaPeriods.Republican])
        {
            RegisterHistoriographicalDesignation("ko", "만주국");
            RegisterHistoriographicalDesignation("mn", "Манж-го");
            RegisterHistoriographicalDesignation("th", "แมนจูกัว");
            RegisterHistoriographicalDesignation("vi", "Mãn Châu Quốc");
            RegisterHistoriographicalDesignation("ja", "満洲国");
            RegisterHistoriographicalDesignation("ru", "Маньчжоу-го");
        }

        /// <summary>
        /// Gets the dynasty name.
        /// </summary>
        public SinosphereDynastyNames Key = SinosphereDynastyNames.Manchukuo;

        /// <summary>
        /// Gets the official state or dynasty name in Japanese.
        /// </summary>
        public string OfficialNameJapanese { get; } = "満洲国";

        /// <inheritdoc />
        public override ReignTitleInfo<ManchukuoReignTitles> GetReignTitle(string title)
            => GetReignTitle(AssertReignTitle(title).ToLowerInvariant() switch
            {
                "大同" or "datong" => ManchukuoReignTitles.Datong,
                "康德" or "kangde" => ManchukuoReignTitles.Kangde,
                _ => throw CreateOutOfReignTitleException<ManchukuoReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<ManchukuoReignTitles>? CreateReignTitle(ManchukuoReignTitles key)
        {
            return key switch
            {
                ManchukuoReignTitles.Datong => new(key, "大同", 1932, 1934),
                ManchukuoReignTitles.Kangde => new(key, "康德", 1934, 1945),
                _ => null
            };
        }
    }
}
