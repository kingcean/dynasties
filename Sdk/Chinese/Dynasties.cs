namespace Violty.Globalization;

public static partial class Dynasties
{
    /// <summary>
    /// Provides reign-title and historical information for 西汉.
    /// </summary>
    public class WesternHanInfo : BaseChineseDynastyInfo<WesternHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WesternHanInfo"/> class.
        /// </summary>
        internal WesternHanInfo()
            : base("西汉", "Western Han", "汉", -202, 9, [ChinesePeriods.Han])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WesternHanReignTitles key)
        {
            return key switch
            {
                WesternHanReignTitles.Jianyuan => new ReignTitleInfo("建元", -140, -135),
                WesternHanReignTitles.Yuanguang => new ReignTitleInfo("元光", -134, -129),
                WesternHanReignTitles.Yuanshuo => new ReignTitleInfo("元朔", -128, -123),
                WesternHanReignTitles.Yuanshou => new ReignTitleInfo("元狩", -122, -117),
                WesternHanReignTitles.Yuanding => new ReignTitleInfo("元鼎", -116, -111),
                WesternHanReignTitles.Yuanfeng => new ReignTitleInfo("元封", -110, -105),
                WesternHanReignTitles.Taichu => new ReignTitleInfo("太初", -104, -101),
                WesternHanReignTitles.Tianhan => new ReignTitleInfo("天汉", -100, -97),
                WesternHanReignTitles.Taishi => new ReignTitleInfo("太始", -96, -93),
                WesternHanReignTitles.Zhenghe => new ReignTitleInfo("征和", -92, -89),
                WesternHanReignTitles.Houyuan => new ReignTitleInfo("后元", -88, -87),
                WesternHanReignTitles.Shiyuan => new ReignTitleInfo("始元", -86, -80),
                WesternHanReignTitles.YuanfengEmperorZhao => new ReignTitleInfo("元凤", -80, -75),
                WesternHanReignTitles.Yuanping => new ReignTitleInfo("元平", -74, -74),
                WesternHanReignTitles.Benshi => new ReignTitleInfo("本始", -73, -70),
                WesternHanReignTitles.Dijie => new ReignTitleInfo("地节", -69, -66),
                WesternHanReignTitles.Yuankang => new ReignTitleInfo("元康", -65, -62),
                WesternHanReignTitles.Shenjue => new ReignTitleInfo("神爵", -61, -58),
                WesternHanReignTitles.Wufeng => new ReignTitleInfo("五凤", -57, -54),
                WesternHanReignTitles.Ganlu => new ReignTitleInfo("甘露", -53, -50),
                WesternHanReignTitles.Huanglong => new ReignTitleInfo("黄龙", -49, -49),
                WesternHanReignTitles.Chuyuan => new ReignTitleInfo("初元", -48, -44),
                WesternHanReignTitles.Yongguang => new ReignTitleInfo("永光", -43, -39),
                WesternHanReignTitles.Jianzhao => new ReignTitleInfo("建昭", -38, -34),
                WesternHanReignTitles.Jingning => new ReignTitleInfo("竟宁", -33, -33),
                WesternHanReignTitles.Jianshi => new ReignTitleInfo("建始", -32, -29),
                WesternHanReignTitles.Heping => new ReignTitleInfo("河平", -28, -25),
                WesternHanReignTitles.Yangshuo => new ReignTitleInfo("阳朔", -24, -21),
                WesternHanReignTitles.Hongjia => new ReignTitleInfo("鸿嘉", -20, -17),
                WesternHanReignTitles.Yongshi => new ReignTitleInfo("永始", -16, -13),
                WesternHanReignTitles.Yuanyan => new ReignTitleInfo("元延", -12, -9),
                WesternHanReignTitles.Suihe => new ReignTitleInfo("绥和", -8, -7),
                WesternHanReignTitles.Jianping => new ReignTitleInfo("建平", -6, -3),
                WesternHanReignTitles.YuanshouEmperorPing => new ReignTitleInfo("元寿", -2, -1),
                WesternHanReignTitles.Yuanshi => new ReignTitleInfo("元始", 1, 5),
                WesternHanReignTitles.Jushe => new ReignTitleInfo("居摄", 6, 8),
                WesternHanReignTitles.Chushi => new ReignTitleInfo("初始", 8, 8),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 新.
    /// </summary>
    public class XinInfo : BaseChineseDynastyInfo<XinReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XinInfo"/> class.
        /// </summary>
        internal XinInfo()
            : base("新", "Xin", "新", 9, 23, [ChinesePeriods.Han])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(XinReignTitles key)
        {
            return key switch
            {
                XinReignTitles.Shijianguo => new ReignTitleInfo("始建国", 9, 13),
                XinReignTitles.Tianfeng => new ReignTitleInfo("天凤", 14, 19),
                XinReignTitles.Dihuang => new ReignTitleInfo("地皇", 20, 23),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 玄汉.
    /// </summary>
    public class XuanhanInfo : BaseChineseDynastyInfo<XuanhanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XuanhanInfo"/> class.
        /// </summary>
        internal XuanhanInfo()
            : base("玄汉", "Xuanhan", "汉", 23, 25, [ChinesePeriods.Han])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(XuanhanReignTitles key)
        {
            return key switch
            {
                XuanhanReignTitles.Gengshi => new ReignTitleInfo("更始", 23, 25),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 东汉.
    /// </summary>
    public class EasternHanInfo : BaseChineseDynastyInfo<EasternHanReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EasternHanInfo"/> class.
        /// </summary>
        internal EasternHanInfo()
            : base("东汉", "Eastern Han", "汉", 25, 220, [ChinesePeriods.Han])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(EasternHanReignTitles key)
        {
            return key switch
            {
                EasternHanReignTitles.Jianwu => new ReignTitleInfo("建武", 25, 56),
                EasternHanReignTitles.JianwuZhongyuan => new ReignTitleInfo("建武中元", 56, 57),
                EasternHanReignTitles.Yongping => new ReignTitleInfo("永平", 58, 75),
                EasternHanReignTitles.Jianchu => new ReignTitleInfo("建初", 76, 84),
                EasternHanReignTitles.Yuanhe => new ReignTitleInfo("元和", 84, 87),
                EasternHanReignTitles.Zhanghe => new ReignTitleInfo("章和", 87, 88),
                EasternHanReignTitles.Yongyuan => new ReignTitleInfo("永元", 89, 105),
                EasternHanReignTitles.Yuanxing => new ReignTitleInfo("元兴", 105, 105),
                EasternHanReignTitles.Yanping => new ReignTitleInfo("延平", 106, 106),
                EasternHanReignTitles.Yongchu => new ReignTitleInfo("永初", 107, 113),
                EasternHanReignTitles.Yuanchu => new ReignTitleInfo("元初", 114, 120),
                EasternHanReignTitles.Yongning => new ReignTitleInfo("永宁", 120, 121),
                EasternHanReignTitles.Jianguang => new ReignTitleInfo("建光", 121, 122),
                EasternHanReignTitles.Yanguang => new ReignTitleInfo("延光", 122, 125),
                EasternHanReignTitles.Yongjian => new ReignTitleInfo("永建", 126, 132),
                EasternHanReignTitles.Yangjia => new ReignTitleInfo("阳嘉", 132, 135),
                EasternHanReignTitles.Yonghe => new ReignTitleInfo("永和", 136, 141),
                EasternHanReignTitles.Hanan => new ReignTitleInfo("汉安", 142, 144),
                EasternHanReignTitles.Jiankang => new ReignTitleInfo("建康", 144, 144),
                EasternHanReignTitles.Yongjia => new ReignTitleInfo("永嘉", 145, 145),
                EasternHanReignTitles.Benchu => new ReignTitleInfo("本初", 146, 146),
                EasternHanReignTitles.Jianhe => new ReignTitleInfo("建和", 147, 149),
                EasternHanReignTitles.Heping => new ReignTitleInfo("和平", 150, 150),
                EasternHanReignTitles.Yuanjia => new ReignTitleInfo("元嘉", 151, 152),
                EasternHanReignTitles.Yongxing => new ReignTitleInfo("永兴", 153, 154),
                EasternHanReignTitles.Yongshou => new ReignTitleInfo("永寿", 155, 158),
                EasternHanReignTitles.Yanxi => new ReignTitleInfo("延熹", 158, 167),
                EasternHanReignTitles.Yongkang => new ReignTitleInfo("永康", 167, 167),
                EasternHanReignTitles.Jianning => new ReignTitleInfo("建宁", 168, 172),
                EasternHanReignTitles.Xiping => new ReignTitleInfo("熹平", 172, 178),
                EasternHanReignTitles.Guanghe => new ReignTitleInfo("光和", 178, 184),
                EasternHanReignTitles.Zhongping => new ReignTitleInfo("中平", 184, 189),
                EasternHanReignTitles.Guangxi => new ReignTitleInfo("光熹", 189, 189),
                EasternHanReignTitles.Zhaoning => new ReignTitleInfo("昭宁", 189, 189),
                EasternHanReignTitles.Yonghan => new ReignTitleInfo("永汉", 189, 189),
                EasternHanReignTitles.Chuping => new ReignTitleInfo("初平", 190, 193),
                EasternHanReignTitles.Xingping => new ReignTitleInfo("兴平", 194, 195),
                EasternHanReignTitles.Jianan => new ReignTitleInfo("建安", 196, 220),
                EasternHanReignTitles.Yankang => new ReignTitleInfo("延康", 220, 220),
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
            : base("曹魏", "Cao Wei", "魏", 220, 265, [ChinesePeriods.ThreeKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(CaoWeiReignTitles key)
        {
            return key switch
            {
                CaoWeiReignTitles.Huangchu => new ReignTitleInfo("黄初", 220, 226),
                CaoWeiReignTitles.Taihe => new ReignTitleInfo("太和", 227, 233),
                CaoWeiReignTitles.Qinglong => new ReignTitleInfo("青龙", 233, 237),
                CaoWeiReignTitles.Jingchu => new ReignTitleInfo("景初", 237, 239),
                CaoWeiReignTitles.Zhengshi => new ReignTitleInfo("正始", 240, 249),
                CaoWeiReignTitles.Jiaping => new ReignTitleInfo("嘉平", 249, 254),
                CaoWeiReignTitles.Zhengyuan => new ReignTitleInfo("正元", 254, 256),
                CaoWeiReignTitles.Ganlu => new ReignTitleInfo("甘露", 256, 260),
                CaoWeiReignTitles.Jingyuan => new ReignTitleInfo("景元", 260, 264),
                CaoWeiReignTitles.Xianxi => new ReignTitleInfo("咸熙", 264, 265),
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
            : base("蜀汉", "Shu Han", "汉", 221, 263, [ChinesePeriods.ThreeKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(ShuHanReignTitles key)
        {
            return key switch
            {
                ShuHanReignTitles.Zhangwu => new ReignTitleInfo("章武", 221, 223),
                ShuHanReignTitles.Jianxing => new ReignTitleInfo("建兴", 223, 237),
                ShuHanReignTitles.Yanxi => new ReignTitleInfo("延熙", 238, 257),
                ShuHanReignTitles.Jingyao => new ReignTitleInfo("景耀", 258, 263),
                ShuHanReignTitles.Yanxing => new ReignTitleInfo("炎兴", 263, 263),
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
            : base("东吴", "Eastern Wu", "吴", 222, 280, [ChinesePeriods.ThreeKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(EasternWuReignTitles key)
        {
            return key switch
            {
                EasternWuReignTitles.Huangwu => new ReignTitleInfo("黄武", 222, 229),
                EasternWuReignTitles.Huanglong => new ReignTitleInfo("黄龙", 229, 231),
                EasternWuReignTitles.Jiahe => new ReignTitleInfo("嘉禾", 232, 238),
                EasternWuReignTitles.Chiwu => new ReignTitleInfo("赤乌", 238, 251),
                EasternWuReignTitles.Taiyuan => new ReignTitleInfo("太元", 251, 252),
                EasternWuReignTitles.Shenfeng => new ReignTitleInfo("神凤", 252, 252),
                EasternWuReignTitles.Jianxing => new ReignTitleInfo("建兴", 252, 253),
                EasternWuReignTitles.Wufeng => new ReignTitleInfo("五凤", 254, 256),
                EasternWuReignTitles.Taiping => new ReignTitleInfo("太平", 256, 258),
                EasternWuReignTitles.Yongan => new ReignTitleInfo("永安", 258, 264),
                EasternWuReignTitles.Yuanxing => new ReignTitleInfo("元兴", 264, 265),
                EasternWuReignTitles.Ganlu => new ReignTitleInfo("甘露", 265, 265),
                EasternWuReignTitles.Baoding => new ReignTitleInfo("宝鼎", 266, 269),
                EasternWuReignTitles.Jianheng => new ReignTitleInfo("建衡", 269, 271),
                EasternWuReignTitles.Fenghuang => new ReignTitleInfo("凤凰", 272, 274),
                EasternWuReignTitles.Tiance => new ReignTitleInfo("天册", 275, 275),
                EasternWuReignTitles.Tianxi => new ReignTitleInfo("天玺", 276, 276),
                EasternWuReignTitles.Tianji => new ReignTitleInfo("天纪", 277, 280),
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
            : base("西晋", "Western Jin", "晋", 265, 316, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WesternJinReignTitles key)
        {
            return key switch
            {
                WesternJinReignTitles.Taishi => new ReignTitleInfo("泰始", 265, 274),
                WesternJinReignTitles.Xianning => new ReignTitleInfo("咸宁", 275, 280),
                WesternJinReignTitles.Taikang => new ReignTitleInfo("太康", 280, 289),
                WesternJinReignTitles.Taixi => new ReignTitleInfo("太熙", 290, 290),
                WesternJinReignTitles.Yongxi => new ReignTitleInfo("永熙", 290, 290),
                WesternJinReignTitles.Yongping => new ReignTitleInfo("永平", 291, 291),
                WesternJinReignTitles.Yuankang => new ReignTitleInfo("元康", 291, 299),
                WesternJinReignTitles.Yongkang => new ReignTitleInfo("永康", 300, 300),
                WesternJinReignTitles.Yongning => new ReignTitleInfo("永宁", 301, 301),
                WesternJinReignTitles.Taian => new ReignTitleInfo("太安", 302, 303),
                WesternJinReignTitles.Yongan => new ReignTitleInfo("永安", 304, 304),
                WesternJinReignTitles.Jianwu => new ReignTitleInfo("建武", 304, 307),
                WesternJinReignTitles.Yongxing => new ReignTitleInfo("永兴", 304, 306),
                WesternJinReignTitles.Guangxi => new ReignTitleInfo("光熙", 306, 306),
                WesternJinReignTitles.Yongjia => new ReignTitleInfo("永嘉", 307, 313),
                WesternJinReignTitles.Jianxing => new ReignTitleInfo("建兴", 313, 317),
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
            : base("东晋", "Eastern Jin", "晋", 317, 420, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(EasternJinReignTitles key)
        {
            return key switch
            {
                EasternJinReignTitles.Jianwu => new ReignTitleInfo("建武", 317, 318),
                EasternJinReignTitles.Daxing => new ReignTitleInfo("大兴", 318, 321),
                EasternJinReignTitles.Yongchang => new ReignTitleInfo("永昌", 322, 322),
                EasternJinReignTitles.Taining => new ReignTitleInfo("太宁", 323, 326),
                EasternJinReignTitles.Xianhe => new ReignTitleInfo("咸和", 326, 334),
                EasternJinReignTitles.Xiankang => new ReignTitleInfo("咸康", 335, 342),
                EasternJinReignTitles.Jianyuan => new ReignTitleInfo("建元", 343, 344),
                EasternJinReignTitles.Yonghe => new ReignTitleInfo("永和", 345, 356),
                EasternJinReignTitles.Shengping => new ReignTitleInfo("升平", 357, 361),
                EasternJinReignTitles.Longhe => new ReignTitleInfo("隆和", 362, 363),
                EasternJinReignTitles.Xingning => new ReignTitleInfo("兴宁", 363, 365),
                EasternJinReignTitles.Taihe => new ReignTitleInfo("太和", 366, 371),
                EasternJinReignTitles.Xianan => new ReignTitleInfo("咸安", 371, 372),
                EasternJinReignTitles.Ningkang => new ReignTitleInfo("宁康", 373, 375),
                EasternJinReignTitles.Taiyuan => new ReignTitleInfo("太元", 376, 396),
                EasternJinReignTitles.Longan => new ReignTitleInfo("隆安", 397, 401),
                EasternJinReignTitles.Yuanxing => new ReignTitleInfo("元兴", 402, 404),
                EasternJinReignTitles.Yixi => new ReignTitleInfo("义熙", 405, 418),
                EasternJinReignTitles.Yuanxi => new ReignTitleInfo("元熙", 419, 420),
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
            : base("成汉", "Cheng Han", "汉", 304, 347, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(ChengHanReignTitles key)
        {
            return key switch
            {
                ChengHanReignTitles.Jianchu => new ReignTitleInfo("建初", 303, 304),
                ChengHanReignTitles.Jianxing => new ReignTitleInfo("建兴", 304, 306),
                ChengHanReignTitles.Yanping => new ReignTitleInfo("晏平", 306, 310),
                ChengHanReignTitles.Yuheng => new ReignTitleInfo("玉衡", 311, 334),
                ChengHanReignTitles.YuhengVariant => new ReignTitleInfo("玉恒", 335, 338),
                ChengHanReignTitles.Hanxing => new ReignTitleInfo("汉兴", 338, 343),
                ChengHanReignTitles.Taihe => new ReignTitleInfo("太和", 344, 346),
                ChengHanReignTitles.Jianing => new ReignTitleInfo("嘉宁", 346, 347),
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
            : base("前赵", "Former Zhao", "赵", 304, 329, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(FormerZhaoReignTitles key)
        {
            return key switch
            {
                FormerZhaoReignTitles.Yuanxi => new ReignTitleInfo("元熙", 304, 308),
                FormerZhaoReignTitles.Yongfeng => new ReignTitleInfo("永凤", 308, 309),
                FormerZhaoReignTitles.Herui => new ReignTitleInfo("河瑞", 309, 310),
                FormerZhaoReignTitles.Guangxing => new ReignTitleInfo("光兴", 310, 311),
                FormerZhaoReignTitles.Jiaping => new ReignTitleInfo("嘉平", 311, 315),
                FormerZhaoReignTitles.Jianyuan => new ReignTitleInfo("建元", 315, 316),
                FormerZhaoReignTitles.Linjia => new ReignTitleInfo("麟嘉", 316, 318),
                FormerZhaoReignTitles.Hanchang => new ReignTitleInfo("汉昌", 318, 318),
                FormerZhaoReignTitles.Guangchu => new ReignTitleInfo("光初", 318, 329),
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
            : base("后赵", "Later Zhao", "赵", 319, 351, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterZhaoReignTitles key)
        {
            return key switch
            {
                LaterZhaoReignTitles.Taihe => new ReignTitleInfo("太和", 328, 330),
                LaterZhaoReignTitles.Jianping => new ReignTitleInfo("建平", 330, 333),
                LaterZhaoReignTitles.Yanxi => new ReignTitleInfo("延熙", 334, 334),
                LaterZhaoReignTitles.Jianwu => new ReignTitleInfo("建武", 335, 348),
                LaterZhaoReignTitles.Taining => new ReignTitleInfo("太宁", 349, 349),
                LaterZhaoReignTitles.Qinglong => new ReignTitleInfo("青龙", 350, 350),
                LaterZhaoReignTitles.Yongning => new ReignTitleInfo("永宁", 350, 351),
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
            : base("前凉", "Former Liang", "凉", 320, 376, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(FormerLiangReignTitles key)
        {
            return key switch
            {
                FormerLiangReignTitles.Jianxing => new ReignTitleInfo("建兴", 317, 353),
                FormerLiangReignTitles.Heping => new ReignTitleInfo("和平", 354, 355),
                FormerLiangReignTitles.Shengping => new ReignTitleInfo("升平", 361, 376),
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
            : base("前燕", "Former Yan", "燕", 337, 370, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(FormerYanReignTitles key)
        {
            return key switch
            {
                FormerYanReignTitles.Yuanxi => new ReignTitleInfo("元玺", 352, 357),
                FormerYanReignTitles.Guangshou => new ReignTitleInfo("光寿", 357, 359),
                FormerYanReignTitles.Jianxi => new ReignTitleInfo("建熙", 360, 370),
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
            : base("前秦", "Former Qin", "秦", 351, 394, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(FormerQinReignTitles key)
        {
            return key switch
            {
                FormerQinReignTitles.Huangshi => new ReignTitleInfo("皇始", 351, 355),
                FormerQinReignTitles.Shouguang => new ReignTitleInfo("寿光", 355, 357),
                FormerQinReignTitles.Yongxing => new ReignTitleInfo("永兴", 357, 359),
                FormerQinReignTitles.Ganlu => new ReignTitleInfo("甘露", 359, 364),
                FormerQinReignTitles.Jianyuan => new ReignTitleInfo("建元", 365, 385),
                FormerQinReignTitles.Taian => new ReignTitleInfo("太安", 385, 386),
                FormerQinReignTitles.Taichu => new ReignTitleInfo("太初", 386, 394),
                FormerQinReignTitles.Yanchu => new ReignTitleInfo("延初", 394, 394),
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
            : base("后秦", "Later Qin", "秦", 384, 417, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterQinReignTitles key)
        {
            return key switch
            {
                LaterQinReignTitles.Baique => new ReignTitleInfo("白雀", 384, 386),
                LaterQinReignTitles.Jianchu => new ReignTitleInfo("建初", 386, 394),
                LaterQinReignTitles.Huangchu => new ReignTitleInfo("皇初", 394, 399),
                LaterQinReignTitles.Hongshi => new ReignTitleInfo("弘始", 399, 416),
                LaterQinReignTitles.Yonghe => new ReignTitleInfo("永和", 416, 417),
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
            : base("后燕", "Later Yan", "燕", 384, 407, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterYanReignTitles key)
        {
            return key switch
            {
                LaterYanReignTitles.Yanyuan => new ReignTitleInfo("燕元", 384, 386),
                LaterYanReignTitles.Jianxing => new ReignTitleInfo("建兴", 386, 396),
                LaterYanReignTitles.Yongkang => new ReignTitleInfo("永康", 396, 398),
                LaterYanReignTitles.Jianping => new ReignTitleInfo("建平", 398, 398),
                LaterYanReignTitles.Changle => new ReignTitleInfo("长乐", 399, 401),
                LaterYanReignTitles.Guangshi => new ReignTitleInfo("光始", 401, 406),
                LaterYanReignTitles.Jianshi => new ReignTitleInfo("建始", 407, 407),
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
            : base("西秦", "Western Qin", "秦", 385, 431, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WesternQinReignTitles key)
        {
            return key switch
            {
                WesternQinReignTitles.Jianyi => new ReignTitleInfo("建义", 385, 388),
                WesternQinReignTitles.Taichu => new ReignTitleInfo("太初", 388, 400),
                WesternQinReignTitles.Gengshi => new ReignTitleInfo("更始", 409, 412),
                WesternQinReignTitles.Yongkang => new ReignTitleInfo("永康", 412, 419),
                WesternQinReignTitles.Jianhong => new ReignTitleInfo("建弘", 420, 428),
                WesternQinReignTitles.Yonghong => new ReignTitleInfo("永弘", 428, 431),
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
            : base("后凉", "Later Liang", "凉", 386, 403, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterLiangReignTitles key)
        {
            return key switch
            {
                LaterLiangReignTitles.Taian => new ReignTitleInfo("太安", 386, 389),
                LaterLiangReignTitles.Linjia => new ReignTitleInfo("麟嘉", 389, 396),
                LaterLiangReignTitles.Longfei => new ReignTitleInfo("龙飞", 396, 399),
                LaterLiangReignTitles.Shending => new ReignTitleInfo("神鼎", 401, 403),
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
            : base("南凉", "Southern Liang", "凉", 397, 414, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SouthernLiangReignTitles key)
        {
            return key switch
            {
                SouthernLiangReignTitles.Taichu => new ReignTitleInfo("太初", 397, 399),
                SouthernLiangReignTitles.Jianhe => new ReignTitleInfo("建和", 400, 401),
                SouthernLiangReignTitles.Hongchang => new ReignTitleInfo("弘昌", 402, 404),
                SouthernLiangReignTitles.Jiaping => new ReignTitleInfo("嘉平", 408, 414),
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
            : base("北凉", "Northern Liang", "凉", 397, 439, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(NorthernLiangReignTitles key)
        {
            return key switch
            {
                NorthernLiangReignTitles.Shenxi => new ReignTitleInfo("神玺", 397, 399),
                NorthernLiangReignTitles.Tianxi => new ReignTitleInfo("天玺", 399, 401),
                NorthernLiangReignTitles.Yongan => new ReignTitleInfo("永安", 401, 412),
                NorthernLiangReignTitles.Xuanshi => new ReignTitleInfo("玄始", 412, 428),
                NorthernLiangReignTitles.Chengxuan => new ReignTitleInfo("承玄", 428, 430),
                NorthernLiangReignTitles.Yihe => new ReignTitleInfo("义和", 431, 433),
                NorthernLiangReignTitles.Yonghe => new ReignTitleInfo("永和", 433, 439),
                NorthernLiangReignTitles.Chengping => new ReignTitleInfo("承平", 443, 460),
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
            : base("西凉", "Western Liang", "凉", 400, 421, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WesternLiangReignTitles key)
        {
            return key switch
            {
                WesternLiangReignTitles.Gengzi => new ReignTitleInfo("庚子", 400, 404),
                WesternLiangReignTitles.Jianchu => new ReignTitleInfo("建初", 405, 417),
                WesternLiangReignTitles.Jiaxing => new ReignTitleInfo("嘉兴", 417, 420),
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
            : base("南燕", "Southern Yan", "燕", 398, 410, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SouthernYanReignTitles key)
        {
            return key switch
            {
                SouthernYanReignTitles.Yanping => new ReignTitleInfo("燕平", 398, 399),
                SouthernYanReignTitles.Jianping => new ReignTitleInfo("建平", 400, 404),
                SouthernYanReignTitles.Taishang => new ReignTitleInfo("太上", 405, 410),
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
            : base("北燕", "Northern Yan", "燕", 407, 436, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(NorthernYanReignTitles key)
        {
            return key switch
            {
                NorthernYanReignTitles.Zhengshi => new ReignTitleInfo("正始", 407, 409),
                NorthernYanReignTitles.Taiping => new ReignTitleInfo("太平", 409, 430),
                NorthernYanReignTitles.Taixing => new ReignTitleInfo("太兴", 431, 436),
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
            : base("胡夏", "Helian Xia", "夏", 407, 431, [ChinesePeriods.Jin])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(XiaOfSixteenKingdomsReignTitles key)
        {
            return key switch
            {
                XiaOfSixteenKingdomsReignTitles.Longsheng => new ReignTitleInfo("龙升", 407, 413),
                XiaOfSixteenKingdomsReignTitles.Fengxiang => new ReignTitleInfo("凤翔", 413, 418),
                XiaOfSixteenKingdomsReignTitles.Changwu => new ReignTitleInfo("昌武", 418, 418),
                XiaOfSixteenKingdomsReignTitles.Zhenxing => new ReignTitleInfo("真兴", 419, 425),
                XiaOfSixteenKingdomsReignTitles.Chengguang => new ReignTitleInfo("承光", 425, 428),
                XiaOfSixteenKingdomsReignTitles.Shengguang => new ReignTitleInfo("胜光", 428, 431),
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
            : base("刘宋", "Liu Song", "宋", 420, 479, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LiuSongReignTitles key)
        {
            return key switch
            {
                LiuSongReignTitles.Yongchu => new ReignTitleInfo("永初", 420, 422),
                LiuSongReignTitles.Jingping => new ReignTitleInfo("景平", 423, 423),
                LiuSongReignTitles.Yuanjia => new ReignTitleInfo("元嘉", 424, 453),
                LiuSongReignTitles.TaichuLiuShao => new ReignTitleInfo("太初", 453, 453),
                LiuSongReignTitles.Xiaojian => new ReignTitleInfo("孝建", 454, 456),
                LiuSongReignTitles.Daming => new ReignTitleInfo("大明", 457, 464),
                LiuSongReignTitles.Yongguang => new ReignTitleInfo("永光", 465, 465),
                LiuSongReignTitles.Jinghe => new ReignTitleInfo("景和", 465, 465),
                LiuSongReignTitles.Taishi => new ReignTitleInfo("泰始", 465, 471),
                LiuSongReignTitles.Taiyu => new ReignTitleInfo("泰豫", 472, 472),
                LiuSongReignTitles.Yuanhui => new ReignTitleInfo("元徽", 473, 477),
                LiuSongReignTitles.Shengming => new ReignTitleInfo("昇明", 477, 479),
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
            : base("南齐", "Southern Qi", "齐", 479, 502, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SouthernQiReignTitles key)
        {
            return key switch
            {
                SouthernQiReignTitles.Jianyuan => new ReignTitleInfo("建元", 479, 482),
                SouthernQiReignTitles.Yongming => new ReignTitleInfo("永明", 483, 493),
                SouthernQiReignTitles.Longchang => new ReignTitleInfo("隆昌", 494, 494),
                SouthernQiReignTitles.Yanxing => new ReignTitleInfo("延兴", 494, 494),
                SouthernQiReignTitles.Jianwu => new ReignTitleInfo("建武", 494, 498),
                SouthernQiReignTitles.Yongtai => new ReignTitleInfo("永泰", 498, 498),
                SouthernQiReignTitles.Yongyuan => new ReignTitleInfo("永元", 499, 501),
                SouthernQiReignTitles.Zhongxing => new ReignTitleInfo("中兴", 501, 502),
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
            : base("梁", "Liang", "梁", 502, 557, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LiangReignTitles key)
        {
            return key switch
            {
                LiangReignTitles.Tianjian => new ReignTitleInfo("天监", 502, 519),
                LiangReignTitles.Putong => new ReignTitleInfo("普通", 520, 527),
                LiangReignTitles.Datong => new ReignTitleInfo("大通", 527, 529),
                LiangReignTitles.Zhongdatong => new ReignTitleInfo("中大通", 529, 534),
                LiangReignTitles.Datong2 => new ReignTitleInfo("大同", 535, 546),
                LiangReignTitles.Zhongdatong2 => new ReignTitleInfo("中大同", 546, 547),
                LiangReignTitles.Taiqing => new ReignTitleInfo("太清", 547, 549),
                LiangReignTitles.Dabao => new ReignTitleInfo("大宝", 550, 551),
                LiangReignTitles.Tianzheng => new ReignTitleInfo("天正", 552, 553),
                LiangReignTitles.Chengsheng => new ReignTitleInfo("承圣", 552, 555),
                LiangReignTitles.Tiancheng => new ReignTitleInfo("天成", 555, 555),
                LiangReignTitles.Shaotai => new ReignTitleInfo("绍泰", 555, 556),
                LiangReignTitles.Taiping => new ReignTitleInfo("太平", 556, 557),
                LiangReignTitles.Tianqi => new ReignTitleInfo("天启", 558, 560),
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
            : base("陈", "Chen", "陈", 557, 589, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(ChenReignTitles key)
        {
            return key switch
            {
                ChenReignTitles.Yongding => new ReignTitleInfo("永定", 557, 559),
                ChenReignTitles.Tianjia => new ReignTitleInfo("天嘉", 560, 566),
                ChenReignTitles.Tiankang => new ReignTitleInfo("天康", 566, 566),
                ChenReignTitles.Guangda => new ReignTitleInfo("光大", 567, 568),
                ChenReignTitles.Taijian => new ReignTitleInfo("太建", 569, 582),
                ChenReignTitles.Zhide => new ReignTitleInfo("至德", 583, 586),
                ChenReignTitles.Zhenming => new ReignTitleInfo("祯明", 587, 589),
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
            : base("北魏", "Northern Wei", "魏", 386, 534, [ChinesePeriods.Jin, ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(NorthernWeiReignTitles key)
        {
            return key switch
            {
                NorthernWeiReignTitles.Dengguo => new ReignTitleInfo("登国", 386, 396),
                NorthernWeiReignTitles.Huangshi => new ReignTitleInfo("皇始", 396, 398),
                NorthernWeiReignTitles.Tianxing => new ReignTitleInfo("天兴", 398, 404),
                NorthernWeiReignTitles.Tianci => new ReignTitleInfo("天赐", 404, 409),
                NorthernWeiReignTitles.Yongxing => new ReignTitleInfo("永兴", 409, 413),
                NorthernWeiReignTitles.Shenrui => new ReignTitleInfo("神瑞", 414, 415),
                NorthernWeiReignTitles.Taichang => new ReignTitleInfo("泰常", 416, 423),
                NorthernWeiReignTitles.Shiguang => new ReignTitleInfo("始光", 424, 428),
                NorthernWeiReignTitles.Shenjia => new ReignTitleInfo("神䴥", 428, 431),
                NorthernWeiReignTitles.Yanhe => new ReignTitleInfo("延和", 432, 434),
                NorthernWeiReignTitles.Taiyan => new ReignTitleInfo("太延", 435, 440),
                NorthernWeiReignTitles.TaipingZhenjun => new ReignTitleInfo("太平真君", 440, 451),
                NorthernWeiReignTitles.Zhengping => new ReignTitleInfo("正平", 451, 452),
                NorthernWeiReignTitles.Chengping => new ReignTitleInfo("承平", 452, 452),
                NorthernWeiReignTitles.Xingan => new ReignTitleInfo("兴安", 452, 454),
                NorthernWeiReignTitles.Xingguang => new ReignTitleInfo("兴光", 454, 455),
                NorthernWeiReignTitles.Taian => new ReignTitleInfo("太安", 455, 459),
                NorthernWeiReignTitles.Heping => new ReignTitleInfo("和平", 460, 465),
                NorthernWeiReignTitles.Tianan => new ReignTitleInfo("天安", 466, 467),
                NorthernWeiReignTitles.Huangxing => new ReignTitleInfo("皇兴", 467, 471),
                NorthernWeiReignTitles.Yanxing => new ReignTitleInfo("延兴", 471, 476),
                NorthernWeiReignTitles.Chengming => new ReignTitleInfo("承明", 476, 476),
                NorthernWeiReignTitles.Taihe => new ReignTitleInfo("太和", 477, 499),
                NorthernWeiReignTitles.Jingming => new ReignTitleInfo("景明", 500, 503),
                NorthernWeiReignTitles.Zhengshi => new ReignTitleInfo("正始", 504, 508),
                NorthernWeiReignTitles.Yongping => new ReignTitleInfo("永平", 508, 512),
                NorthernWeiReignTitles.Yanchang => new ReignTitleInfo("延昌", 512, 515),
                NorthernWeiReignTitles.Xiping => new ReignTitleInfo("熙平", 516, 518),
                NorthernWeiReignTitles.Shengui => new ReignTitleInfo("神龟", 518, 520),
                NorthernWeiReignTitles.Zhengguang => new ReignTitleInfo("正光", 520, 525),
                NorthernWeiReignTitles.Xiaochang => new ReignTitleInfo("孝昌", 525, 528),
                NorthernWeiReignTitles.Wutai => new ReignTitleInfo("武泰", 528, 528),
                NorthernWeiReignTitles.Jianyi => new ReignTitleInfo("建义", 528, 528),
                NorthernWeiReignTitles.Yongan => new ReignTitleInfo("永安", 528, 530),
                NorthernWeiReignTitles.Jianming => new ReignTitleInfo("建明", 530, 531),
                NorthernWeiReignTitles.Putai => new ReignTitleInfo("普泰", 531, 532),
                NorthernWeiReignTitles.Zhongxing => new ReignTitleInfo("中兴", 531, 532),
                NorthernWeiReignTitles.YongxingAfterZhongxing => new ReignTitleInfo("永兴", 532, 532),
                NorthernWeiReignTitles.Yongxi => new ReignTitleInfo("永熙", 532, 534),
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
            : base("东魏", "Eastern Wei", "魏", 534, 550, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(EasternWeiReignTitles key)
        {
            return key switch
            {
                EasternWeiReignTitles.Tianping => new ReignTitleInfo("天平", 534, 537),
                EasternWeiReignTitles.Yuanxiang => new ReignTitleInfo("元象", 538, 539),
                EasternWeiReignTitles.Xinghe => new ReignTitleInfo("兴和", 539, 542),
                EasternWeiReignTitles.Wuding => new ReignTitleInfo("武定", 543, 550),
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
            : base("西魏", "Western Wei", "魏", 535, 557, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WesternWeiReignTitles key)
        {
            return key switch
            {
                WesternWeiReignTitles.Datong => new ReignTitleInfo("大统", 535, 556),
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
            : base("北齐", "Northern Qi", "齐", 550, 577, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(NorthernQiReignTitles key)
        {
            return key switch
            {
                NorthernQiReignTitles.Tianbao => new ReignTitleInfo("天保", 550, 559),
                NorthernQiReignTitles.Qianming => new ReignTitleInfo("乾明", 560, 560),
                NorthernQiReignTitles.Huangjian => new ReignTitleInfo("皇建", 560, 561),
                NorthernQiReignTitles.Taining => new ReignTitleInfo("太宁", 561, 562),
                NorthernQiReignTitles.Heqing => new ReignTitleInfo("河清", 562, 565),
                NorthernQiReignTitles.Tiantong => new ReignTitleInfo("天统", 565, 569),
                NorthernQiReignTitles.Wuping => new ReignTitleInfo("武平", 570, 576),
                NorthernQiReignTitles.Longhua => new ReignTitleInfo("隆化", 576, 576),
                NorthernQiReignTitles.Chengguang => new ReignTitleInfo("承光", 577, 577),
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
            : base("北周", "Northern Zhou", "周", 557, 581, [ChinesePeriods.NorthernAndSouthern])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(NorthernZhouReignTitles key)
        {
            return key switch
            {
                NorthernZhouReignTitles.Wucheng => new ReignTitleInfo("武成", 559, 560),
                NorthernZhouReignTitles.Baoding => new ReignTitleInfo("保定", 561, 565),
                NorthernZhouReignTitles.Tianhe => new ReignTitleInfo("天和", 566, 572),
                NorthernZhouReignTitles.Jiande => new ReignTitleInfo("建德", 572, 578),
                NorthernZhouReignTitles.Xuanzheng => new ReignTitleInfo("宣政", 578, 578),
                NorthernZhouReignTitles.Daxiang => new ReignTitleInfo("大象", 579, 580),
                NorthernZhouReignTitles.Dading => new ReignTitleInfo("大定", 581, 581),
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
            : base("隋", "Sui", "隋", 581, 618, [ChinesePeriods.Sui])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SuiReignTitles key)
        {
            return key switch
            {
                SuiReignTitles.Kaihuang => new ReignTitleInfo("开皇", 581, 600),
                SuiReignTitles.Renshou => new ReignTitleInfo("仁寿", 601, 604),
                SuiReignTitles.Daye => new ReignTitleInfo("大业", 605, 618),
                SuiReignTitles.Yining => new ReignTitleInfo("义宁", 617, 618),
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
            : base("后梁", "Later Liang", "梁", 907, 923, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterLiangOfFiveDynastiesReignTitles key)
        {
            return key switch
            {
                LaterLiangOfFiveDynastiesReignTitles.Kaiping => new ReignTitleInfo("开平", 907, 911),
                LaterLiangOfFiveDynastiesReignTitles.Qianhua => new ReignTitleInfo("乾化", 911, 915),
                LaterLiangOfFiveDynastiesReignTitles.Fengli => new ReignTitleInfo("凤历", 913, 913),
                LaterLiangOfFiveDynastiesReignTitles.Zhenming => new ReignTitleInfo("贞明", 915, 921),
                LaterLiangOfFiveDynastiesReignTitles.Longde => new ReignTitleInfo("龙德", 921, 923),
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
            : base("后唐", "Later Tang", "唐", 923, 936, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterTangReignTitles key)
        {
            return key switch
            {
                LaterTangReignTitles.Tongguang => new ReignTitleInfo("同光", 923, 926),
                LaterTangReignTitles.Tiancheng => new ReignTitleInfo("天成", 926, 930),
                LaterTangReignTitles.Changxing => new ReignTitleInfo("长兴", 930, 934),
                LaterTangReignTitles.Yingshun => new ReignTitleInfo("应顺", 934, 934),
                LaterTangReignTitles.Qingtai => new ReignTitleInfo("清泰", 934, 936),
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
            : base("后晋", "Later Jin", "晋", 936, 947, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterJinOfFiveDynastiesReignTitles key)
        {
            return key switch
            {
                LaterJinOfFiveDynastiesReignTitles.Tianfu => new ReignTitleInfo("天福", 936, 944),
                LaterJinOfFiveDynastiesReignTitles.Kaiyun => new ReignTitleInfo("开运", 944, 947),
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
            : base("后汉", "Later Han", "汉", 947, 951, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterHanReignTitles key)
        {
            return key switch
            {
                LaterHanReignTitles.Tianfu => new ReignTitleInfo("天福", 947, 947),
                LaterHanReignTitles.Qianyou => new ReignTitleInfo("乾祐", 948, 951),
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
            : base("后周", "Later Zhou", "周", 951, 960, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterZhouReignTitles key)
        {
            return key switch
            {
                LaterZhouReignTitles.Guangshun => new ReignTitleInfo("广顺", 951, 953),
                LaterZhouReignTitles.Xiande => new ReignTitleInfo("显德", 954, 960),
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
            : base("前蜀", "Former Shu", "蜀", 907, 925, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(FormerShuReignTitles key)
        {
            return key switch
            {
                FormerShuReignTitles.Wucheng => new ReignTitleInfo("武成", 908, 910),
                FormerShuReignTitles.Yongping => new ReignTitleInfo("永平", 911, 915),
                FormerShuReignTitles.Tongzheng => new ReignTitleInfo("通正", 916, 916),
                FormerShuReignTitles.Tianhan => new ReignTitleInfo("天汉", 917, 917),
                FormerShuReignTitles.Guangtian => new ReignTitleInfo("光天", 918, 918),
                FormerShuReignTitles.Qiande => new ReignTitleInfo("乾德", 919, 924),
                FormerShuReignTitles.Xiankang => new ReignTitleInfo("咸康", 925, 925),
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
            : base("后蜀", "Later Shu", "蜀", 934, 965, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterShuReignTitles key)
        {
            return key switch
            {
                LaterShuReignTitles.Mingde => new ReignTitleInfo("明德", 934, 938),
                LaterShuReignTitles.Guangzheng => new ReignTitleInfo("广政", 938, 965),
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
            : base("杨吴", "Yang Wu", "吴", 902, 937, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WuOfTenKingdomsReignTitles key)
        {
            return key switch
            {
                WuOfTenKingdomsReignTitles.Tianyou => new ReignTitleInfo("天祐", 907, 919),
                WuOfTenKingdomsReignTitles.Wuyi => new ReignTitleInfo("武义", 919, 921),
                WuOfTenKingdomsReignTitles.Shunyi => new ReignTitleInfo("顺义", 921, 927),
                WuOfTenKingdomsReignTitles.Qianzhen => new ReignTitleInfo("乾贞", 927, 929),
                WuOfTenKingdomsReignTitles.Dahe => new ReignTitleInfo("大和", 929, 935),
                WuOfTenKingdomsReignTitles.Tianzuo => new ReignTitleInfo("天祚", 935, 937),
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
            : base("南唐", "Southern Tang", "唐", 937, 975, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SouthernTangReignTitles key)
        {
            return key switch
            {
                SouthernTangReignTitles.Shengyuan => new ReignTitleInfo("昇元", 937, 943),
                SouthernTangReignTitles.Baoda => new ReignTitleInfo("保大", 943, 957),
                SouthernTangReignTitles.Zhongxing => new ReignTitleInfo("中兴", 958, 958),
                SouthernTangReignTitles.Jiaotai => new ReignTitleInfo("交泰", 958, 958),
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
            : base("吴越", "Wuyue", "吴越", 907, 978, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WuyueReignTitles key)
        {
            return key switch
            {
                WuyueReignTitles.Tianbao => new ReignTitleInfo("天宝", 908, 912),
                WuyueReignTitles.Baoda => new ReignTitleInfo("宝大", 924, 925),
                WuyueReignTitles.Baozheng => new ReignTitleInfo("宝正", 926, 931),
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
            : base("闽", "Min", "闽", 909, 945, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(MinReignTitles key)
        {
            return key switch
            {
                MinReignTitles.Longqi => new ReignTitleInfo("龙启", 933, 934),
                MinReignTitles.Yonghe => new ReignTitleInfo("永和", 935, 935),
                MinReignTitles.Tongwen => new ReignTitleInfo("通文", 936, 939),
                MinReignTitles.Yonglong => new ReignTitleInfo("永隆", 939, 944),
                MinReignTitles.Tiande => new ReignTitleInfo("天德", 943, 945),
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
            : base("南汉", "Southern Han", "汉", 917, 971, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SouthernHanReignTitles key)
        {
            return key switch
            {
                SouthernHanReignTitles.Qianheng => new ReignTitleInfo("乾亨", 917, 925),
                SouthernHanReignTitles.Bailong => new ReignTitleInfo("白龙", 925, 928),
                SouthernHanReignTitles.Dayou => new ReignTitleInfo("大有", 928, 942),
                SouthernHanReignTitles.Guangtian => new ReignTitleInfo("光天", 942, 943),
                SouthernHanReignTitles.Yingqian => new ReignTitleInfo("应乾", 943, 943),
                SouthernHanReignTitles.Qianhe => new ReignTitleInfo("乾和", 943, 958),
                SouthernHanReignTitles.Dabao => new ReignTitleInfo("大宝", 958, 971),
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
            : base("北汉", "Northern Han", "汉", 951, 979, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(NorthernHanReignTitles key)
        {
            return key switch
            {
                NorthernHanReignTitles.Tianhui => new ReignTitleInfo("天会", 957, 973),
                NorthernHanReignTitles.Guangyun => new ReignTitleInfo("广运", 974, 979),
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
            : base("马楚", "Ma Chu", "楚", 907, 951, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SouthernChuReignTitles key)
        {
            return key switch
            {
                SouthernChuReignTitles.Baoda => new ReignTitleInfo("保大", 950, 951),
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
            : base("荆南", "Jingnan", "南平", 924, 963, [ChinesePeriods.FiveDynastiesAndTenKingdoms])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(JingnanReignTitles key)
        {
            return key switch
            {
                JingnanReignTitles.Qianzhen => new ReignTitleInfo("乾贞", 928, 929),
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
            : base("唐", "Tang", "唐", 618, 907, [ChinesePeriods.Tang])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(TangReignTitles key)
        {
            return key switch
            {
                TangReignTitles.Wude => new ReignTitleInfo("武德", 618, 626),
                TangReignTitles.Zhenguan => new ReignTitleInfo("贞观", 627, 649),
                TangReignTitles.Yonghui => new ReignTitleInfo("永徽", 650, 655),
                TangReignTitles.Xianqing => new ReignTitleInfo("显庆", 656, 661),
                TangReignTitles.Longshuo => new ReignTitleInfo("龙朔", 661, 663),
                TangReignTitles.Linde => new ReignTitleInfo("麟德", 664, 665),
                TangReignTitles.Qianfeng => new ReignTitleInfo("乾封", 666, 668),
                TangReignTitles.Zongzhang => new ReignTitleInfo("总章", 668, 670),
                TangReignTitles.Xianheng => new ReignTitleInfo("咸亨", 670, 674),
                TangReignTitles.ShangyuanGaozong => new ReignTitleInfo("上元", 674, 676),
                TangReignTitles.Yifeng => new ReignTitleInfo("仪凤", 676, 679),
                TangReignTitles.Tiaolu => new ReignTitleInfo("调露", 679, 680),
                TangReignTitles.Yonglong => new ReignTitleInfo("永隆", 680, 681),
                TangReignTitles.Kaiyao => new ReignTitleInfo("开耀", 681, 682),
                TangReignTitles.Yongchun => new ReignTitleInfo("永淳", 682, 683),
                TangReignTitles.Hongdao => new ReignTitleInfo("弘道", 683, 684),
                TangReignTitles.Sisheng => new ReignTitleInfo("嗣圣", 684, 684),
                TangReignTitles.Wenming => new ReignTitleInfo("文明", 684, 684),
                TangReignTitles.Guangzhai => new ReignTitleInfo("光宅", 684, 685),
                TangReignTitles.Chuigong => new ReignTitleInfo("垂拱", 685, 689),
                TangReignTitles.Yongchang => new ReignTitleInfo("永昌", 689, 689),
                TangReignTitles.Zaichu => new ReignTitleInfo("载初", 689, 690),
                TangReignTitles.Tianshou => new ReignTitleInfo("天授", 690, 692),
                TangReignTitles.Ruyi => new ReignTitleInfo("如意", 692, 692),
                TangReignTitles.Changshou => new ReignTitleInfo("长寿", 692, 694),
                TangReignTitles.Yanzai => new ReignTitleInfo("延载", 694, 694),
                TangReignTitles.Zhengsheng => new ReignTitleInfo("证圣", 694, 695),
                TangReignTitles.TianceWansui => new ReignTitleInfo("天册万岁", 695, 696),
                TangReignTitles.WansuiDengfeng => new ReignTitleInfo("万岁登封", 696, 696),
                TangReignTitles.WansuiTongtian => new ReignTitleInfo("万岁通天", 696, 697),
                TangReignTitles.Shengong => new ReignTitleInfo("神功", 697, 697),
                TangReignTitles.Shengli => new ReignTitleInfo("圣历", 698, 700),
                TangReignTitles.Jiushi => new ReignTitleInfo("久视", 700, 701),
                TangReignTitles.ChangAn => new ReignTitleInfo("长安", 701, 705),
                TangReignTitles.Shenlong => new ReignTitleInfo("神龙", 705, 707),
                TangReignTitles.Jinglong => new ReignTitleInfo("景龙", 707, 710),
                TangReignTitles.Tanglong => new ReignTitleInfo("唐隆", 710, 710),
                TangReignTitles.Jingyun => new ReignTitleInfo("景云", 710, 712),
                TangReignTitles.Taiji => new ReignTitleInfo("太极", 712, 712),
                TangReignTitles.Yanhe => new ReignTitleInfo("延和", 712, 712),
                TangReignTitles.Xiantian => new ReignTitleInfo("先天", 712, 713),
                TangReignTitles.Kaiyuan => new ReignTitleInfo("开元", 713, 742),
                TangReignTitles.Tianbao => new ReignTitleInfo("天宝", 742, 756),
                TangReignTitles.Zhide => new ReignTitleInfo("至德", 756, 758),
                TangReignTitles.Qianyuan => new ReignTitleInfo("乾元", 758, 760),
                TangReignTitles.ShangyuanSuzong => new ReignTitleInfo("上元", 760, 761),
                TangReignTitles.Baoying => new ReignTitleInfo("宝应", 762, 763),
                TangReignTitles.Guangde => new ReignTitleInfo("广德", 763, 765),
                TangReignTitles.Yongtai => new ReignTitleInfo("永泰", 765, 766),
                TangReignTitles.Dali => new ReignTitleInfo("大历", 766, 780),
                TangReignTitles.Jianzhong => new ReignTitleInfo("建中", 780, 784),
                TangReignTitles.Xingyuan => new ReignTitleInfo("兴元", 784, 784),
                TangReignTitles.Zhenyuan => new ReignTitleInfo("贞元", 785, 805),
                TangReignTitles.Yongzhen => new ReignTitleInfo("永贞", 805, 805),
                TangReignTitles.Yuanhe => new ReignTitleInfo("元和", 806, 821),
                TangReignTitles.Changqing => new ReignTitleInfo("长庆", 821, 824),
                TangReignTitles.Baoli => new ReignTitleInfo("宝历", 825, 827),
                TangReignTitles.Dahe => new ReignTitleInfo("大和", 827, 836),
                TangReignTitles.Kaicheng => new ReignTitleInfo("开成", 836, 840),
                TangReignTitles.Huichang => new ReignTitleInfo("会昌", 841, 846),
                TangReignTitles.Dazhong => new ReignTitleInfo("大中", 847, 860),
                TangReignTitles.Xiantong => new ReignTitleInfo("咸通", 860, 874),
                TangReignTitles.Qianfu => new ReignTitleInfo("乾符", 874, 879),
                TangReignTitles.Guangming => new ReignTitleInfo("广明", 880, 881),
                TangReignTitles.Zhonghe => new ReignTitleInfo("中和", 881, 885),
                TangReignTitles.Guangqi => new ReignTitleInfo("光启", 885, 888),
                TangReignTitles.Wende => new ReignTitleInfo("文德", 888, 888),
                TangReignTitles.Longji => new ReignTitleInfo("龙纪", 889, 889),
                TangReignTitles.Dashun => new ReignTitleInfo("大顺", 890, 891),
                TangReignTitles.Jingfu => new ReignTitleInfo("景福", 892, 893),
                TangReignTitles.Qianning => new ReignTitleInfo("乾宁", 894, 898),
                TangReignTitles.Guanghua => new ReignTitleInfo("光化", 898, 900),
                TangReignTitles.Tianfu => new ReignTitleInfo("天复", 901, 904),
                TangReignTitles.Tianyou => new ReignTitleInfo("天祐", 904, 907),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 北宋.
    /// </summary>
    public class SongInfo : BaseChineseDynastyInfo<SongReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SongInfo"/> class.
        /// </summary>
        internal SongInfo()
            : base("北宋", "Northern Song", "宋", 960, 1127, [ChinesePeriods.SongAndContemporaries])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SongReignTitles key)
        {
            return key switch
            {
                SongReignTitles.Jianlong => new ReignTitleInfo("建隆", 960, 963),
                SongReignTitles.Qiande => new ReignTitleInfo("乾德", 963, 968),
                SongReignTitles.Kaibao => new ReignTitleInfo("开宝", 968, 976),
                SongReignTitles.TaipingXingguo => new ReignTitleInfo("太平兴国", 976, 984),
                SongReignTitles.Yongxi => new ReignTitleInfo("雍熙", 984, 988),
                SongReignTitles.Duangong => new ReignTitleInfo("端拱", 988, 990),
                SongReignTitles.Chunhua => new ReignTitleInfo("淳化", 990, 995),
                SongReignTitles.Zhidao => new ReignTitleInfo("至道", 995, 997),
                SongReignTitles.Xianping => new ReignTitleInfo("咸平", 998, 1003),
                SongReignTitles.Jingde => new ReignTitleInfo("景德", 1004, 1007),
                SongReignTitles.DazhongXiangfu => new ReignTitleInfo("大中祥符", 1008, 1016),
                SongReignTitles.Tianxi => new ReignTitleInfo("天禧", 1017, 1021),
                SongReignTitles.Qianxing => new ReignTitleInfo("乾兴", 1022, 1022),
                SongReignTitles.Tiansheng => new ReignTitleInfo("天圣", 1023, 1032),
                SongReignTitles.Mingdao => new ReignTitleInfo("明道", 1032, 1033),
                SongReignTitles.Jingyou => new ReignTitleInfo("景祐", 1034, 1038),
                SongReignTitles.Baoyuan => new ReignTitleInfo("宝元", 1038, 1040),
                SongReignTitles.Kangding => new ReignTitleInfo("康定", 1040, 1041),
                SongReignTitles.Qingli => new ReignTitleInfo("庆历", 1041, 1048),
                SongReignTitles.Huangyou => new ReignTitleInfo("皇祐", 1049, 1054),
                SongReignTitles.Zhihe => new ReignTitleInfo("至和", 1054, 1056),
                SongReignTitles.Jiayou => new ReignTitleInfo("嘉祐", 1056, 1063),
                SongReignTitles.Zhiping => new ReignTitleInfo("治平", 1064, 1067),
                SongReignTitles.Xining => new ReignTitleInfo("熙宁", 1068, 1077),
                SongReignTitles.Yuanfeng => new ReignTitleInfo("元丰", 1078, 1085),
                SongReignTitles.Yuanyou => new ReignTitleInfo("元祐", 1086, 1094),
                SongReignTitles.Shaosheng => new ReignTitleInfo("绍圣", 1094, 1098),
                SongReignTitles.Yuanfu => new ReignTitleInfo("元符", 1098, 1100),
                SongReignTitles.JianzhongJingguo => new ReignTitleInfo("建中靖国", 1101, 1101),
                SongReignTitles.Chongning => new ReignTitleInfo("崇宁", 1102, 1106),
                SongReignTitles.Daguan => new ReignTitleInfo("大观", 1107, 1110),
                SongReignTitles.Zhenghe => new ReignTitleInfo("政和", 1111, 1118),
                SongReignTitles.Chonghe => new ReignTitleInfo("重和", 1118, 1119),
                SongReignTitles.Xuanhe => new ReignTitleInfo("宣和", 1119, 1125),
                SongReignTitles.Jingkang => new ReignTitleInfo("靖康", 1126, 1127),
                SongReignTitles.Jianyan => new ReignTitleInfo("建炎", 1127, 1130),
                SongReignTitles.Shaoxing => new ReignTitleInfo("绍兴", 1131, 1162),
                SongReignTitles.Longxing => new ReignTitleInfo("隆兴", 1163, 1164),
                SongReignTitles.Qiandao => new ReignTitleInfo("乾道", 1165, 1173),
                SongReignTitles.Chunxi => new ReignTitleInfo("淳熙", 1174, 1189),
                SongReignTitles.Shaoxi => new ReignTitleInfo("绍熙", 1190, 1194),
                SongReignTitles.Qingyuan => new ReignTitleInfo("庆元", 1195, 1200),
                SongReignTitles.Jiatai => new ReignTitleInfo("嘉泰", 1201, 1204),
                SongReignTitles.Kaixi => new ReignTitleInfo("开禧", 1205, 1207),
                SongReignTitles.Jiading => new ReignTitleInfo("嘉定", 1208, 1224),
                SongReignTitles.Baoqing => new ReignTitleInfo("宝庆", 1225, 1227),
                SongReignTitles.Shaoding => new ReignTitleInfo("绍定", 1228, 1233),
                SongReignTitles.Duanping => new ReignTitleInfo("端平", 1234, 1236),
                SongReignTitles.Jiaxi => new ReignTitleInfo("嘉熙", 1237, 1240),
                SongReignTitles.Chunyou => new ReignTitleInfo("淳祐", 1241, 1252),
                SongReignTitles.Baoyou => new ReignTitleInfo("宝祐", 1253, 1258),
                SongReignTitles.Kaiqing => new ReignTitleInfo("开庆", 1259, 1259),
                SongReignTitles.Jingding => new ReignTitleInfo("景定", 1260, 1264),
                SongReignTitles.Xianchun => new ReignTitleInfo("咸淳", 1265, 1274),
                SongReignTitles.Deyou => new ReignTitleInfo("德祐", 1275, 1276),
                SongReignTitles.Jingyan => new ReignTitleInfo("景炎", 1276, 1278),
                SongReignTitles.Xiangxing => new ReignTitleInfo("祥兴", 1278, 1279),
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
            : base("辽", "Liao", "辽", 916, 1125, [ChinesePeriods.FiveDynastiesAndTenKingdoms, ChinesePeriods.SongAndContemporaries])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LiaoReignTitles key)
        {
            return key switch
            {
                LiaoReignTitles.Shence => new ReignTitleInfo("神册", 916, 921),
                LiaoReignTitles.Tianzan => new ReignTitleInfo("天赞", 922, 925),
                LiaoReignTitles.Tianxian => new ReignTitleInfo("天显", 926, 937),
                LiaoReignTitles.Huitong => new ReignTitleInfo("会同", 938, 946),
                LiaoReignTitles.Datong => new ReignTitleInfo("大同", 947, 947),
                LiaoReignTitles.Tianlu => new ReignTitleInfo("天禄", 947, 950),
                LiaoReignTitles.Yingli => new ReignTitleInfo("应历", 951, 968),
                LiaoReignTitles.Baoning => new ReignTitleInfo("保宁", 969, 978),
                LiaoReignTitles.Qianheng => new ReignTitleInfo("乾亨", 979, 982),
                LiaoReignTitles.Tonghe => new ReignTitleInfo("统和", 983, 1011),
                LiaoReignTitles.Kaitai => new ReignTitleInfo("开泰", 1012, 1021),
                LiaoReignTitles.Taiping => new ReignTitleInfo("太平", 1021, 1030),
                LiaoReignTitles.Jingfu => new ReignTitleInfo("景福", 1031, 1032),
                LiaoReignTitles.Chongxi => new ReignTitleInfo("重熙", 1032, 1055),
                LiaoReignTitles.Qingning => new ReignTitleInfo("清宁", 1055, 1064),
                LiaoReignTitles.Xianyong => new ReignTitleInfo("咸雍", 1065, 1074),
                LiaoReignTitles.Dakang => new ReignTitleInfo("大康", 1075, 1084),
                LiaoReignTitles.Daan => new ReignTitleInfo("大安", 1085, 1094),
                LiaoReignTitles.Shouchang => new ReignTitleInfo("寿昌", 1095, 1101),
                LiaoReignTitles.Qiantong => new ReignTitleInfo("乾统", 1101, 1110),
                LiaoReignTitles.Tianqing => new ReignTitleInfo("天庆", 1111, 1120),
                LiaoReignTitles.Baoda => new ReignTitleInfo("保大", 1121, 1125),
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
            : base("西辽", "Western Liao", "辽", 1124, 1218, [ChinesePeriods.SongAndContemporaries])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WesternLiaoReignTitles key)
        {
            return key switch
            {
                WesternLiaoReignTitles.Yanching => new ReignTitleInfo("延庆", 1124, 1133),
                WesternLiaoReignTitles.Kangguo => new ReignTitleInfo("康国", 1134, 1143),
                WesternLiaoReignTitles.Xianqing => new ReignTitleInfo("咸清", 1144, 1150),
                WesternLiaoReignTitles.Shaoxing => new ReignTitleInfo("绍兴", 1151, 1163),
                WesternLiaoReignTitles.Chongfu => new ReignTitleInfo("崇福", 1164, 1177),
                WesternLiaoReignTitles.Tianxi => new ReignTitleInfo("天禧", 1178, 1211),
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
            : base("西夏", "Western Xia", "夏", 1038, 1227, [ChinesePeriods.SongAndContemporaries])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(WesternXiaReignTitles key)
        {
            return key switch
            {
                WesternXiaReignTitles.Xiandao => new ReignTitleInfo("显道", 1032, 1034),
                WesternXiaReignTitles.Kaiyun => new ReignTitleInfo("开运", 1034, 1036),
                WesternXiaReignTitles.Guangyun => new ReignTitleInfo("广运", 1036, 1038),
                WesternXiaReignTitles.Daqing => new ReignTitleInfo("大庆", 1038, 1038),
                WesternXiaReignTitles.TianshouLifayanzuo => new ReignTitleInfo("天授礼法延祚", 1038, 1048),
                WesternXiaReignTitles.Yansiningguo => new ReignTitleInfo("延嗣宁国", 1049, 1049),
                WesternXiaReignTitles.TianyouChuisheng => new ReignTitleInfo("天祐垂圣", 1050, 1052),
                WesternXiaReignTitles.FushengChengdao => new ReignTitleInfo("福圣承道", 1053, 1056),
                WesternXiaReignTitles.Chaduo => new ReignTitleInfo("奲都", 1057, 1062),
                WesternXiaReignTitles.Gonghua => new ReignTitleInfo("拱化", 1063, 1067),
                WesternXiaReignTitles.Qiandao => new ReignTitleInfo("乾道", 1068, 1070),
                WesternXiaReignTitles.TianciLishengGuoqing => new ReignTitleInfo("天赐礼盛国庆", 1071, 1075),
                WesternXiaReignTitles.Daan => new ReignTitleInfo("大安", 1076, 1085),
                WesternXiaReignTitles.TiananLiding => new ReignTitleInfo("天安礼定", 1086, 1086),
                WesternXiaReignTitles.TianyiZhiping => new ReignTitleInfo("天仪治平", 1086, 1089),
                WesternXiaReignTitles.TianyouMinan => new ReignTitleInfo("天祐民安", 1090, 1097),
                WesternXiaReignTitles.Yongan => new ReignTitleInfo("永安", 1098, 1100),
                WesternXiaReignTitles.Zhengguan => new ReignTitleInfo("贞观", 1101, 1113),
                WesternXiaReignTitles.Yongning => new ReignTitleInfo("雍宁", 1114, 1118),
                WesternXiaReignTitles.Yuande => new ReignTitleInfo("元德", 1119, 1127),
                WesternXiaReignTitles.Zhengde => new ReignTitleInfo("正德", 1127, 1134),
                WesternXiaReignTitles.Dade => new ReignTitleInfo("大德", 1135, 1139),
                WesternXiaReignTitles.DaqingLater => new ReignTitleInfo("大庆", 1140, 1143),
                WesternXiaReignTitles.Renqing => new ReignTitleInfo("人庆", 1144, 1148),
                WesternXiaReignTitles.Tiansheng => new ReignTitleInfo("天盛", 1149, 1169),
                WesternXiaReignTitles.Qianyou => new ReignTitleInfo("乾祐", 1170, 1193),
                WesternXiaReignTitles.Tianqing => new ReignTitleInfo("天庆", 1194, 1205),
                WesternXiaReignTitles.Huangjian => new ReignTitleInfo("皇建", 1210, 1211),
                WesternXiaReignTitles.Guangding => new ReignTitleInfo("光定", 1211, 1222),
                WesternXiaReignTitles.Qianding => new ReignTitleInfo("乾定", 1223, 1226),
                WesternXiaReignTitles.Baoyi => new ReignTitleInfo("宝义", 1226, 1227),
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
            : base("金", "Jin", "金", 1115, 1234, [ChinesePeriods.SongAndContemporaries])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(JinReignTitles key)
        {
            return key switch
            {
                JinReignTitles.Shouguo => new ReignTitleInfo("收国", 1115, 1118),
                JinReignTitles.Tianfu => new ReignTitleInfo("天辅", 1117, 1123),
                JinReignTitles.Tianhui => new ReignTitleInfo("天会", 1123, 1137),
                JinReignTitles.Tianjuan => new ReignTitleInfo("天眷", 1138, 1140),
                JinReignTitles.Huangtong => new ReignTitleInfo("皇统", 1141, 1149),
                JinReignTitles.Tiande => new ReignTitleInfo("天德", 1149, 1153),
                JinReignTitles.Zhenyuan => new ReignTitleInfo("贞元", 1153, 1156),
                JinReignTitles.Zhenglong => new ReignTitleInfo("正隆", 1156, 1161),
                JinReignTitles.Dading => new ReignTitleInfo("大定", 1161, 1189),
                JinReignTitles.Mingchang => new ReignTitleInfo("明昌", 1190, 1196),
                JinReignTitles.Chengan => new ReignTitleInfo("承安", 1196, 1200),
                JinReignTitles.Taihe => new ReignTitleInfo("泰和", 1201, 1208),
                JinReignTitles.Daan => new ReignTitleInfo("大安", 1209, 1211),
                JinReignTitles.Chongqing => new ReignTitleInfo("崇庆", 1212, 1213),
                JinReignTitles.Zhining => new ReignTitleInfo("至宁", 1213, 1213),
                JinReignTitles.Zhenyou => new ReignTitleInfo("贞祐", 1213, 1217),
                JinReignTitles.Xingding => new ReignTitleInfo("兴定", 1217, 1222),
                JinReignTitles.Yuanguang => new ReignTitleInfo("元光", 1222, 1223),
                JinReignTitles.Zhengda => new ReignTitleInfo("正大", 1224, 1232),
                JinReignTitles.Kaixing => new ReignTitleInfo("开兴", 1232, 1232),
                JinReignTitles.Tianxing => new ReignTitleInfo("天兴", 1232, 1234),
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
            : base("元", "Yuan", "大元", 1271, 1368, [ChinesePeriods.Yuan])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(YuanReignTitles key)
        {
            return key switch
            {
                YuanReignTitles.Zhongtong => new ReignTitleInfo("中统", 1260, 1264),
                YuanReignTitles.Zhiyuan => new ReignTitleInfo("至元", 1264, 1294),
                YuanReignTitles.Yuanzhen => new ReignTitleInfo("元贞", 1295, 1297),
                YuanReignTitles.Dade => new ReignTitleInfo("大德", 1297, 1307),
                YuanReignTitles.Zhida => new ReignTitleInfo("至大", 1308, 1311),
                YuanReignTitles.Huangqing => new ReignTitleInfo("皇庆", 1312, 1313),
                YuanReignTitles.Yanyou => new ReignTitleInfo("延祐", 1314, 1320),
                YuanReignTitles.Zhizhi => new ReignTitleInfo("至治", 1321, 1323),
                YuanReignTitles.Taiding => new ReignTitleInfo("泰定", 1324, 1328),
                YuanReignTitles.Zhihe => new ReignTitleInfo("致和", 1328, 1328),
                YuanReignTitles.Tianshun => new ReignTitleInfo("天顺", 1328, 1328),
                YuanReignTitles.Tianli => new ReignTitleInfo("天历", 1328, 1330),
                YuanReignTitles.Zhishun => new ReignTitleInfo("至顺", 1330, 1333),
                YuanReignTitles.Yuantong => new ReignTitleInfo("元统", 1333, 1335),
                YuanReignTitles.ZhiyuanHuizong => new ReignTitleInfo("至元", 1335, 1340),
                YuanReignTitles.Zhizheng => new ReignTitleInfo("至正", 1341, 1370),
                YuanReignTitles.Xuanguang => new ReignTitleInfo("宣光", 1371, 1378),
                YuanReignTitles.Tianyuan => new ReignTitleInfo("天元", 1379, 1388),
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
            : base("武周", "Wu Zhou", "周", 690, 705, [ChinesePeriods.Tang])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(TangReignTitles key)
        {
            return key switch
            {
                TangReignTitles.Wude => new ReignTitleInfo("武德", 618, 626),
                TangReignTitles.Zhenguan => new ReignTitleInfo("贞观", 627, 649),
                TangReignTitles.Yonghui => new ReignTitleInfo("永徽", 650, 655),
                TangReignTitles.Xianqing => new ReignTitleInfo("显庆", 656, 661),
                TangReignTitles.Longshuo => new ReignTitleInfo("龙朔", 661, 663),
                TangReignTitles.Linde => new ReignTitleInfo("麟德", 664, 665),
                TangReignTitles.Qianfeng => new ReignTitleInfo("乾封", 666, 668),
                TangReignTitles.Zongzhang => new ReignTitleInfo("总章", 668, 670),
                TangReignTitles.Xianheng => new ReignTitleInfo("咸亨", 670, 674),
                TangReignTitles.ShangyuanGaozong => new ReignTitleInfo("上元", 674, 676),
                TangReignTitles.Yifeng => new ReignTitleInfo("仪凤", 676, 679),
                TangReignTitles.Tiaolu => new ReignTitleInfo("调露", 679, 680),
                TangReignTitles.Yonglong => new ReignTitleInfo("永隆", 680, 681),
                TangReignTitles.Kaiyao => new ReignTitleInfo("开耀", 681, 682),
                TangReignTitles.Yongchun => new ReignTitleInfo("永淳", 682, 683),
                TangReignTitles.Hongdao => new ReignTitleInfo("弘道", 683, 684),
                TangReignTitles.Sisheng => new ReignTitleInfo("嗣圣", 684, 684),
                TangReignTitles.Wenming => new ReignTitleInfo("文明", 684, 684),
                TangReignTitles.Guangzhai => new ReignTitleInfo("光宅", 684, 685),
                TangReignTitles.Chuigong => new ReignTitleInfo("垂拱", 685, 689),
                TangReignTitles.Yongchang => new ReignTitleInfo("永昌", 689, 689),
                TangReignTitles.Zaichu => new ReignTitleInfo("载初", 689, 690),
                TangReignTitles.Tianshou => new ReignTitleInfo("天授", 690, 692),
                TangReignTitles.Ruyi => new ReignTitleInfo("如意", 692, 692),
                TangReignTitles.Changshou => new ReignTitleInfo("长寿", 692, 694),
                TangReignTitles.Yanzai => new ReignTitleInfo("延载", 694, 694),
                TangReignTitles.Zhengsheng => new ReignTitleInfo("证圣", 694, 695),
                TangReignTitles.TianceWansui => new ReignTitleInfo("天册万岁", 695, 696),
                TangReignTitles.WansuiDengfeng => new ReignTitleInfo("万岁登封", 696, 696),
                TangReignTitles.WansuiTongtian => new ReignTitleInfo("万岁通天", 696, 697),
                TangReignTitles.Shengong => new ReignTitleInfo("神功", 697, 697),
                TangReignTitles.Shengli => new ReignTitleInfo("圣历", 698, 700),
                TangReignTitles.Jiushi => new ReignTitleInfo("久视", 700, 701),
                TangReignTitles.ChangAn => new ReignTitleInfo("长安", 701, 705),
                TangReignTitles.Shenlong => new ReignTitleInfo("神龙", 705, 707),
                TangReignTitles.Jinglong => new ReignTitleInfo("景龙", 707, 710),
                TangReignTitles.Tanglong => new ReignTitleInfo("唐隆", 710, 710),
                TangReignTitles.Jingyun => new ReignTitleInfo("景云", 710, 712),
                TangReignTitles.Taiji => new ReignTitleInfo("太极", 712, 712),
                TangReignTitles.Yanhe => new ReignTitleInfo("延和", 712, 712),
                TangReignTitles.Xiantian => new ReignTitleInfo("先天", 712, 713),
                TangReignTitles.Kaiyuan => new ReignTitleInfo("开元", 713, 742),
                TangReignTitles.Tianbao => new ReignTitleInfo("天宝", 742, 756),
                TangReignTitles.Zhide => new ReignTitleInfo("至德", 756, 758),
                TangReignTitles.Qianyuan => new ReignTitleInfo("乾元", 758, 760),
                TangReignTitles.ShangyuanSuzong => new ReignTitleInfo("上元", 760, 761),
                TangReignTitles.Baoying => new ReignTitleInfo("宝应", 762, 763),
                TangReignTitles.Guangde => new ReignTitleInfo("广德", 763, 765),
                TangReignTitles.Yongtai => new ReignTitleInfo("永泰", 765, 766),
                TangReignTitles.Dali => new ReignTitleInfo("大历", 766, 780),
                TangReignTitles.Jianzhong => new ReignTitleInfo("建中", 780, 784),
                TangReignTitles.Xingyuan => new ReignTitleInfo("兴元", 784, 784),
                TangReignTitles.Zhenyuan => new ReignTitleInfo("贞元", 785, 805),
                TangReignTitles.Yongzhen => new ReignTitleInfo("永贞", 805, 805),
                TangReignTitles.Yuanhe => new ReignTitleInfo("元和", 806, 821),
                TangReignTitles.Changqing => new ReignTitleInfo("长庆", 821, 824),
                TangReignTitles.Baoli => new ReignTitleInfo("宝历", 825, 827),
                TangReignTitles.Dahe => new ReignTitleInfo("大和", 827, 836),
                TangReignTitles.Kaicheng => new ReignTitleInfo("开成", 836, 840),
                TangReignTitles.Huichang => new ReignTitleInfo("会昌", 841, 846),
                TangReignTitles.Dazhong => new ReignTitleInfo("大中", 847, 860),
                TangReignTitles.Xiantong => new ReignTitleInfo("咸通", 860, 874),
                TangReignTitles.Qianfu => new ReignTitleInfo("乾符", 874, 879),
                TangReignTitles.Guangming => new ReignTitleInfo("广明", 880, 881),
                TangReignTitles.Zhonghe => new ReignTitleInfo("中和", 881, 885),
                TangReignTitles.Guangqi => new ReignTitleInfo("光启", 885, 888),
                TangReignTitles.Wende => new ReignTitleInfo("文德", 888, 888),
                TangReignTitles.Longji => new ReignTitleInfo("龙纪", 889, 889),
                TangReignTitles.Dashun => new ReignTitleInfo("大顺", 890, 891),
                TangReignTitles.Jingfu => new ReignTitleInfo("景福", 892, 893),
                TangReignTitles.Qianning => new ReignTitleInfo("乾宁", 894, 898),
                TangReignTitles.Guanghua => new ReignTitleInfo("光化", 898, 900),
                TangReignTitles.Tianfu => new ReignTitleInfo("天复", 901, 904),
                TangReignTitles.Tianyou => new ReignTitleInfo("天祐", 904, 907),
                _ => null,
            };
        }
    }

    /// <summary>
    /// Provides reign-title and historical information for 南宋.
    /// </summary>
    public class SouthernSongInfo : BaseChineseDynastyInfo<SongReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SouthernSongInfo"/> class.
        /// </summary>
        internal SouthernSongInfo()
            : base("南宋", "Southern Song", "宋", 1127, 1279, [ChinesePeriods.SongAndContemporaries])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(SongReignTitles key)
        {
            return key switch
            {
                SongReignTitles.Jianlong => new ReignTitleInfo("建隆", 960, 963),
                SongReignTitles.Qiande => new ReignTitleInfo("乾德", 963, 968),
                SongReignTitles.Kaibao => new ReignTitleInfo("开宝", 968, 976),
                SongReignTitles.TaipingXingguo => new ReignTitleInfo("太平兴国", 976, 984),
                SongReignTitles.Yongxi => new ReignTitleInfo("雍熙", 984, 988),
                SongReignTitles.Duangong => new ReignTitleInfo("端拱", 988, 990),
                SongReignTitles.Chunhua => new ReignTitleInfo("淳化", 990, 995),
                SongReignTitles.Zhidao => new ReignTitleInfo("至道", 995, 997),
                SongReignTitles.Xianping => new ReignTitleInfo("咸平", 998, 1003),
                SongReignTitles.Jingde => new ReignTitleInfo("景德", 1004, 1007),
                SongReignTitles.DazhongXiangfu => new ReignTitleInfo("大中祥符", 1008, 1016),
                SongReignTitles.Tianxi => new ReignTitleInfo("天禧", 1017, 1021),
                SongReignTitles.Qianxing => new ReignTitleInfo("乾兴", 1022, 1022),
                SongReignTitles.Tiansheng => new ReignTitleInfo("天圣", 1023, 1032),
                SongReignTitles.Mingdao => new ReignTitleInfo("明道", 1032, 1033),
                SongReignTitles.Jingyou => new ReignTitleInfo("景祐", 1034, 1038),
                SongReignTitles.Baoyuan => new ReignTitleInfo("宝元", 1038, 1040),
                SongReignTitles.Kangding => new ReignTitleInfo("康定", 1040, 1041),
                SongReignTitles.Qingli => new ReignTitleInfo("庆历", 1041, 1048),
                SongReignTitles.Huangyou => new ReignTitleInfo("皇祐", 1049, 1054),
                SongReignTitles.Zhihe => new ReignTitleInfo("至和", 1054, 1056),
                SongReignTitles.Jiayou => new ReignTitleInfo("嘉祐", 1056, 1063),
                SongReignTitles.Zhiping => new ReignTitleInfo("治平", 1064, 1067),
                SongReignTitles.Xining => new ReignTitleInfo("熙宁", 1068, 1077),
                SongReignTitles.Yuanfeng => new ReignTitleInfo("元丰", 1078, 1085),
                SongReignTitles.Yuanyou => new ReignTitleInfo("元祐", 1086, 1094),
                SongReignTitles.Shaosheng => new ReignTitleInfo("绍圣", 1094, 1098),
                SongReignTitles.Yuanfu => new ReignTitleInfo("元符", 1098, 1100),
                SongReignTitles.JianzhongJingguo => new ReignTitleInfo("建中靖国", 1101, 1101),
                SongReignTitles.Chongning => new ReignTitleInfo("崇宁", 1102, 1106),
                SongReignTitles.Daguan => new ReignTitleInfo("大观", 1107, 1110),
                SongReignTitles.Zhenghe => new ReignTitleInfo("政和", 1111, 1118),
                SongReignTitles.Chonghe => new ReignTitleInfo("重和", 1118, 1119),
                SongReignTitles.Xuanhe => new ReignTitleInfo("宣和", 1119, 1125),
                SongReignTitles.Jingkang => new ReignTitleInfo("靖康", 1126, 1127),
                SongReignTitles.Jianyan => new ReignTitleInfo("建炎", 1127, 1130),
                SongReignTitles.Shaoxing => new ReignTitleInfo("绍兴", 1131, 1162),
                SongReignTitles.Longxing => new ReignTitleInfo("隆兴", 1163, 1164),
                SongReignTitles.Qiandao => new ReignTitleInfo("乾道", 1165, 1173),
                SongReignTitles.Chunxi => new ReignTitleInfo("淳熙", 1174, 1189),
                SongReignTitles.Shaoxi => new ReignTitleInfo("绍熙", 1190, 1194),
                SongReignTitles.Qingyuan => new ReignTitleInfo("庆元", 1195, 1200),
                SongReignTitles.Jiatai => new ReignTitleInfo("嘉泰", 1201, 1204),
                SongReignTitles.Kaixi => new ReignTitleInfo("开禧", 1205, 1207),
                SongReignTitles.Jiading => new ReignTitleInfo("嘉定", 1208, 1224),
                SongReignTitles.Baoqing => new ReignTitleInfo("宝庆", 1225, 1227),
                SongReignTitles.Shaoding => new ReignTitleInfo("绍定", 1228, 1233),
                SongReignTitles.Duanping => new ReignTitleInfo("端平", 1234, 1236),
                SongReignTitles.Jiaxi => new ReignTitleInfo("嘉熙", 1237, 1240),
                SongReignTitles.Chunyou => new ReignTitleInfo("淳祐", 1241, 1252),
                SongReignTitles.Baoyou => new ReignTitleInfo("宝祐", 1253, 1258),
                SongReignTitles.Kaiqing => new ReignTitleInfo("开庆", 1259, 1259),
                SongReignTitles.Jingding => new ReignTitleInfo("景定", 1260, 1264),
                SongReignTitles.Xianchun => new ReignTitleInfo("咸淳", 1265, 1274),
                SongReignTitles.Deyou => new ReignTitleInfo("德祐", 1275, 1276),
                SongReignTitles.Jingyan => new ReignTitleInfo("景炎", 1276, 1278),
                SongReignTitles.Xiangxing => new ReignTitleInfo("祥兴", 1278, 1279),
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
            : base("北元", "Northern Yuan", "元", 1368, 1635, [ChinesePeriods.Ming, ChinesePeriods.Qing])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(YuanReignTitles key)
        {
            return key switch
            {
                YuanReignTitles.Zhongtong => new ReignTitleInfo("中统", 1260, 1264),
                YuanReignTitles.Zhiyuan => new ReignTitleInfo("至元", 1264, 1294),
                YuanReignTitles.Yuanzhen => new ReignTitleInfo("元贞", 1295, 1297),
                YuanReignTitles.Dade => new ReignTitleInfo("大德", 1297, 1307),
                YuanReignTitles.Zhida => new ReignTitleInfo("至大", 1308, 1311),
                YuanReignTitles.Huangqing => new ReignTitleInfo("皇庆", 1312, 1313),
                YuanReignTitles.Yanyou => new ReignTitleInfo("延祐", 1314, 1320),
                YuanReignTitles.Zhizhi => new ReignTitleInfo("至治", 1321, 1323),
                YuanReignTitles.Taiding => new ReignTitleInfo("泰定", 1324, 1328),
                YuanReignTitles.Zhihe => new ReignTitleInfo("致和", 1328, 1328),
                YuanReignTitles.Tianshun => new ReignTitleInfo("天顺", 1328, 1328),
                YuanReignTitles.Tianli => new ReignTitleInfo("天历", 1328, 1330),
                YuanReignTitles.Zhishun => new ReignTitleInfo("至顺", 1330, 1333),
                YuanReignTitles.Yuantong => new ReignTitleInfo("元统", 1333, 1335),
                YuanReignTitles.ZhiyuanHuizong => new ReignTitleInfo("至元", 1335, 1340),
                YuanReignTitles.Zhizheng => new ReignTitleInfo("至正", 1341, 1370),
                YuanReignTitles.Xuanguang => new ReignTitleInfo("宣光", 1371, 1378),
                YuanReignTitles.Tianyuan => new ReignTitleInfo("天元", 1379, 1388),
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
            : base("明", "Ming", "大明", 1368, 1644, [Dynasties.ChinesePeriods.Ming])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(MingReignTitles key)
        {
            return key switch
            {
                MingReignTitles.Hongwu => new ReignTitleInfo("洪武", 1368, 1398),
                MingReignTitles.Jianwen => new ReignTitleInfo("建文", 1399, 1402),
                MingReignTitles.Yongle => new ReignTitleInfo("永乐", 1403, 1424),
                MingReignTitles.Hongxi => new ReignTitleInfo("洪熙", 1425, 1425),
                MingReignTitles.Xuande => new ReignTitleInfo("宣德", 1426, 1435),
                MingReignTitles.Zhengtong => new ReignTitleInfo("正统", 1436, 1449),
                MingReignTitles.Jingtai => new ReignTitleInfo("景泰", 1450, 1457),
                MingReignTitles.Tianshun => new ReignTitleInfo("天顺", 1457, 1464),
                MingReignTitles.Chenghua => new ReignTitleInfo("成化", 1465, 1487),
                MingReignTitles.Hongzhi => new ReignTitleInfo("弘治", 1488, 1505),
                MingReignTitles.Zhengde => new ReignTitleInfo("正德", 1506, 1521),
                MingReignTitles.Jiajing => new ReignTitleInfo("嘉靖", 1522, 1566),
                MingReignTitles.Longqing => new ReignTitleInfo("隆庆", 1567, 1572),
                MingReignTitles.Wanli => new ReignTitleInfo("万历", 1573, 1620),
                MingReignTitles.Taichang => new ReignTitleInfo("泰昌", 1620, 1620),
                MingReignTitles.Tianqi => new ReignTitleInfo("天启", 1621, 1627),
                MingReignTitles.Chongzhen => new ReignTitleInfo("崇祯", 1628, 1644),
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
            : base("清", "Qing", "大清", "ᡩᠠᡳᠴᡳᠩ ᡤᡠᡵᡠᠨ", 1636, 1912, [Dynasties.ChinesePeriods.Qing])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(QingReignTitles key)
        {
            return key switch
            {
                QingReignTitles.Chongde => new ReignTitleInfo("崇德", 1636, 1643),
                QingReignTitles.Shunzhi => new ReignTitleInfo("顺治", 1644, 1661),
                QingReignTitles.Kangxi => new ReignTitleInfo("康熙", 1662, 1722),
                QingReignTitles.Yongzheng => new ReignTitleInfo("雍正", 1723, 1735),
                QingReignTitles.Qianlong => new ReignTitleInfo("乾隆", 1736, 1795),
                QingReignTitles.Jiaqing => new ReignTitleInfo("嘉庆", 1796, 1820),
                QingReignTitles.Daoguang => new ReignTitleInfo("道光", 1821, 1850),
                QingReignTitles.Xianfeng => new ReignTitleInfo("咸丰", 1851, 1861),
                QingReignTitles.Tongzhi => new ReignTitleInfo("同治", 1862, 1874),
                QingReignTitles.Guangxu => new ReignTitleInfo("光绪", 1875, 1908),
                QingReignTitles.Xuantong => new ReignTitleInfo("宣统", 1909, 1911),
                _ => null
            };
        }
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
            : base("后金", "Later Jin (Jurchen)", "金", "ᠠᡳᠰᡳᠨ ᡤᡠᡵᡠᠨ", 1616, 1636, [Dynasties.ChinesePeriods.Qing])
        {
        }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterJinReignTitles key)
        {
            return key switch
            {
                LaterJinReignTitles.Tianming => new ReignTitleInfo("天命", 1616, 1626),
                LaterJinReignTitles.Tiangcong => new ReignTitleInfo("天聪", 1627, 1636),
                _ => null
            };
        }
    }
}
