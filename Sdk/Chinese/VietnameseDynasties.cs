namespace Violty.Globalization;

public static partial class Dynasties
{
    /// <summary>
    /// Provides information about the Early Lý dynasty.
    /// </summary>
    public class EarlyLyInfo : BaseVietnameseDynastyInfo<EarlyLyReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EarlyLyInfo"/> class.
        /// </summary>
        internal EarlyLyInfo() : base("Nhà Tiền Lý", "前李朝", "Early Ly", "万春", 544, 602, [VietnamesePeriods.NorthernDomination, ChinesePeriods.NorthernAndSouthern, ChinesePeriods.Sui]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(EarlyLyReignTitles key) => key switch
        {
            EarlyLyReignTitles.ThienDuc => new("天德", 544, 548),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Đinh dynasty.
    /// </summary>
    public class DinhInfo : BaseVietnameseDynastyInfo<DinhReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DinhInfo"/> class.
        /// </summary>
        internal DinhInfo() : base("Nhà Đinh", "丁朝", "Dinh", "大瞿越", 968, 980, [VietnamesePeriods.Independence, ChinesePeriods.FiveDynastiesAndTenKingdoms, ChinesePeriods.SongAndContemporaries]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(DinhReignTitles key) => key switch
        {
            DinhReignTitles.ThaiBinh => new("太平", 970, 980),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Early Lê dynasty.
    /// </summary>
    public class EarlyLeInfo : BaseVietnameseDynastyInfo<EarlyLeReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EarlyLeInfo"/> class.
        /// </summary>
        internal EarlyLeInfo() : base("Nhà Tiền Lê", "前黎朝", "Early Le", "大瞿越", 980, 1009, [VietnamesePeriods.Independence, ChinesePeriods.SongAndContemporaries]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(EarlyLeReignTitles key) => key switch
        {
            EarlyLeReignTitles.ThienPhuc => new("天福", 980, 988),
            EarlyLeReignTitles.HungThong => new("兴统", 989, 993),
            EarlyLeReignTitles.UngThien => new("应天", 994, 1007),
            EarlyLeReignTitles.CanhThuy => new("景瑞", 1008, 1009),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Lý dynasty.
    /// </summary>
    /// <remarks>The official name changed from 大瞿越 to 大越 during this dynasty.</remarks>
    public class LyInfo : BaseVietnameseDynastyInfo<LyReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LyInfo"/> class.
        /// </summary>
        internal LyInfo() : base("Nhà Lý", "李朝", "Ly", "大越", 1009, 1225, [VietnamesePeriods.Independence, ChinesePeriods.SongAndContemporaries]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LyReignTitles key) => key switch
        {
            LyReignTitles.ThuanThien => new("顺天", 1010, 1028),
            LyReignTitles.ThienThanh => new("天成", 1028, 1034),
            LyReignTitles.ThongThuy => new("通瑞", 1034, 1039),
            LyReignTitles.CanPhuHuuDao => new("乾符有道", 1039, 1042),
            LyReignTitles.MinhDao => new("明道", 1042, 1044),
            LyReignTitles.ThienCamThanhVu => new("天感圣武", 1044, 1049),
            LyReignTitles.SungHungDaiBao => new("崇兴大宝", 1049, 1054),
            LyReignTitles.LongThuyThaiBinh => new("龙瑞太平", 1054, 1058),
            LyReignTitles.ChuongThanhGiaKhanh => new("彰圣嘉庆", 1059, 1066),
            LyReignTitles.LongChuongThienTu => new("龙章天嗣", 1066, 1068),
            LyReignTitles.ThienHuongBaoTuong => new("天贶宝象", 1068, 1069),
            LyReignTitles.ThanVu => new("神武", 1069, 1072),
            LyReignTitles.ThaiNinh => new("太宁", 1072, 1076),
            LyReignTitles.AnhVuChieuThang => new("英武昭胜", 1076, 1085),
            LyReignTitles.QuangHuu => new("广祐", 1085, 1092),
            LyReignTitles.HoiPhong => new("会丰", 1092, 1100),
            LyReignTitles.LongPhuNguyenHoa => new("龙符元化", 1101, 1109),
            LyReignTitles.HoiTuongDaiKhanh => new("会祥大庆", 1110, 1119),
            LyReignTitles.ThienPhuDueVu => new("天符睿武", 1120, 1126),
            LyReignTitles.ThienPhuKhanhTho => new("天符庆寿", 1127, 1127),
            LyReignTitles.ThienThuan => new("天顺", 1128, 1132),
            LyReignTitles.ThienChuongBaoTu => new("天彰宝嗣", 1133, 1138),
            LyReignTitles.ThieuMinh => new("绍明", 1138, 1140),
            LyReignTitles.DaiDinh => new("大定", 1140, 1162),
            LyReignTitles.ChinhLongBaoUng => new("政隆宝应", 1163, 1174),
            LyReignTitles.ThienCamChiBao => new("天感至宝", 1174, 1175),
            LyReignTitles.TrinhPhu => new("贞符", 1176, 1186),
            LyReignTitles.ThienTuGiaThuy => new("天资嘉瑞", 1186, 1202),
            LyReignTitles.ThienGiaBaoHuu => new("天嘉宝祐", 1202, 1205),
            LyReignTitles.TriBinhLongUng => new("治平龙应", 1205, 1210),
            LyReignTitles.KienGia => new("建嘉", 1211, 1224),
            LyReignTitles.CanNinh => new("乾宁", 1214, 1216),
            LyReignTitles.ThienChuongHuuDao => new("天彰有道", 1224, 1225),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Trần dynasty.
    /// </summary>
    public class TranInfo : BaseVietnameseDynastyInfo<TranReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TranInfo"/> class.
        /// </summary>
        internal TranInfo() : base("Nhà Trần", "陈朝", "Tran", "大越", 1225, 1400, [VietnamesePeriods.Independence, ChinesePeriods.SongAndContemporaries, ChinesePeriods.Yuan, ChinesePeriods.Ming]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(TranReignTitles key) => key switch
        {
            TranReignTitles.KienTrung => new("建中", 1225, 1232),
            TranReignTitles.ThienUngChinhBinh => new("天应政平", 1232, 1251),
            TranReignTitles.NguyenPhong => new("元丰", 1251, 1258),
            TranReignTitles.ThieuLong => new("绍隆", 1258, 1272),
            TranReignTitles.BaoPhu => new("宝符", 1273, 1278),
            TranReignTitles.ThieuBao => new("绍宝", 1279, 1285),
            TranReignTitles.TrungHung => new("重兴", 1285, 1293),
            TranReignTitles.HungLong => new("兴隆", 1293, 1314),
            TranReignTitles.DaiKhanh => new("大庆", 1314, 1323),
            TranReignTitles.KhaiThai => new("开泰", 1324, 1329),
            TranReignTitles.KhaiHuu => new("开祐", 1329, 1341),
            TranReignTitles.ThieuPhong => new("绍丰", 1341, 1357),
            TranReignTitles.DaiTri => new("大治", 1358, 1369),
            TranReignTitles.DaiDinh => new("大定", 1369, 1370),
            TranReignTitles.ThieuKhanh => new("绍庆", 1370, 1372),
            TranReignTitles.LongKhanh => new("隆庆", 1373, 1377),
            TranReignTitles.XuongPhu => new("昌符", 1377, 1388),
            TranReignTitles.QuangThai => new("光泰", 1388, 1398),
            TranReignTitles.KienTan => new("建新", 1398, 1400),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Hồ dynasty.
    /// </summary>
    public class HoInfo : BaseVietnameseDynastyInfo<HoReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HoInfo"/> class.
        /// </summary>
        internal HoInfo() : base("Nhà Hồ", "胡朝", "Ho", "大虞", 1400, 1407, [VietnamesePeriods.Independence, ChinesePeriods.Ming]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(HoReignTitles key) => key switch
        {
            HoReignTitles.ThanhNguyen => new("圣元", 1400, 1400),
            HoReignTitles.ThieuThanh => new("绍成", 1401, 1402),
            HoReignTitles.KhaiDai => new("开大", 1403, 1407),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Later Trần dynasty.
    /// </summary>
    public class LaterTranInfo : BaseVietnameseDynastyInfo<LaterTranReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaterTranInfo"/> class.
        /// </summary>
        internal LaterTranInfo() : base("Nhà Hậu Trần", "后陈朝", "Later Tran", "大越", 1407, 1413, [VietnamesePeriods.Independence, ChinesePeriods.Ming]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(LaterTranReignTitles key) => key switch
        {
            LaterTranReignTitles.HungKhanh => new("兴庆", 1407, 1409),
            LaterTranReignTitles.TrungQuang => new("重光", 1409, 1413),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the initial Later Lê dynasty.
    /// </summary>
    public class PrimitiveLeInfo : BaseVietnameseDynastyInfo<PrimitiveLeReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PrimitiveLeInfo"/> class.
        /// </summary>
        internal PrimitiveLeInfo() : base("Nhà Lê sơ", "初黎朝", "Initial Le", "大越", 1428, 1527, [VietnamesePeriods.Independence, ChinesePeriods.Ming]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(PrimitiveLeReignTitles key) => key switch
        {
            PrimitiveLeReignTitles.ThuanThien => new("顺天", 1428, 1433),
            PrimitiveLeReignTitles.ThieuBinh => new("绍平", 1434, 1439),
            PrimitiveLeReignTitles.DaiBao => new("大宝", 1440, 1442),
            PrimitiveLeReignTitles.DaiHoa => new("大和", 1443, 1453),
            PrimitiveLeReignTitles.DienNinh => new("延宁", 1454, 1459),
            PrimitiveLeReignTitles.ThienHung => new("天兴", 1459, 1460),
            PrimitiveLeReignTitles.QuangThuan => new("光顺", 1460, 1469),
            PrimitiveLeReignTitles.HongDuc => new("洪德", 1470, 1497),
            PrimitiveLeReignTitles.CanhThong => new("景统", 1498, 1504),
            PrimitiveLeReignTitles.ThaiTrinh => new("泰贞", 1504, 1504),
            PrimitiveLeReignTitles.DoanKhanh => new("端庆", 1505, 1509),
            PrimitiveLeReignTitles.HongThuan => new("洪顺", 1509, 1516),
            PrimitiveLeReignTitles.QuangThieu => new("光绍", 1516, 1522),
            PrimitiveLeReignTitles.ThongNguyen => new("统元", 1522, 1527),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Mạc dynasty through 1592.
    /// </summary>
    public class MacInfo : BaseVietnameseDynastyInfo<MacReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MacInfo"/> class.
        /// </summary>
        internal MacInfo() : base("Nhà Mạc", "莫朝", "Mac", "大越", 1527, 1592, [VietnamesePeriods.Independence, ChinesePeriods.Ming]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(MacReignTitles key) => key switch
        {
            MacReignTitles.MinhDuc => new("明德", 1527, 1529),
            MacReignTitles.DaiChinh => new("大正", 1530, 1540),
            MacReignTitles.QuangHoa => new("广和", 1541, 1546),
            MacReignTitles.VinhDinh => new("永定", 1547, 1548),
            MacReignTitles.CanhLich => new("景历", 1548, 1555),
            MacReignTitles.QuangBao => new("光宝", 1555, 1564),
            MacReignTitles.ThuanPhuc => new("淳福", 1565, 1568),
            MacReignTitles.SungKhang => new("崇康", 1568, 1578),
            MacReignTitles.DienThanh => new("延成", 1578, 1585),
            MacReignTitles.DoanThai => new("端泰", 1585, 1588),
            MacReignTitles.HungTri => new("兴治", 1588, 1591),
            MacReignTitles.HongNinh => new("洪宁", 1591, 1592),
            MacReignTitles.VuAn => new("武安", 1592, 1592),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the restored Later Lê dynasty.
    /// </summary>
    public class RestoredLeInfo : BaseVietnameseDynastyInfo<RestoredLeReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RestoredLeInfo"/> class.
        /// </summary>
        internal RestoredLeInfo() : base("Nhà Lê trung hưng", "黎中兴朝", "Restored Le", "大越", 1533, 1789, [VietnamesePeriods.Independence, ChinesePeriods.Ming, ChinesePeriods.Qing]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(RestoredLeReignTitles key) => key switch
        {
            RestoredLeReignTitles.NguyenHoa => new("元和", 1533, 1548),
            RestoredLeReignTitles.ThuanBinh => new("顺平", 1549, 1556),
            RestoredLeReignTitles.ThienHuu => new("天祐", 1557, 1557),
            RestoredLeReignTitles.ChinhTri => new("正治", 1558, 1571),
            RestoredLeReignTitles.HongPhuc => new("洪福", 1572, 1572),
            RestoredLeReignTitles.GiaThai => new("嘉泰", 1573, 1577),
            RestoredLeReignTitles.QuangHung => new("光兴", 1578, 1599),
            RestoredLeReignTitles.ThanDuc => new("慎德", 1600, 1600),
            RestoredLeReignTitles.HoangDinh => new("弘定", 1600, 1619),
            RestoredLeReignTitles.VinhTo => new("永祚", 1619, 1629),
            RestoredLeReignTitles.DucLong => new("德隆", 1629, 1635),
            RestoredLeReignTitles.DuongHoa => new("阳和", 1635, 1643),
            RestoredLeReignTitles.PhucThai => new("福泰", 1643, 1649),
            RestoredLeReignTitles.KhanhDuc => new("庆德", 1649, 1653),
            RestoredLeReignTitles.ThinhDuc => new("盛德", 1653, 1658),
            RestoredLeReignTitles.VinhTho => new("永寿", 1658, 1662),
            RestoredLeReignTitles.VanKhanh => new("万庆", 1662, 1662),
            RestoredLeReignTitles.CanhTri => new("景治", 1663, 1671),
            RestoredLeReignTitles.DuongDuc => new("阳德", 1672, 1674),
            RestoredLeReignTitles.DucNguyen => new("德元", 1674, 1675),
            RestoredLeReignTitles.VinhTri => new("永治", 1676, 1680),
            RestoredLeReignTitles.ChinhHoa => new("正和", 1680, 1705),
            RestoredLeReignTitles.VinhThinh => new("永盛", 1705, 1720),
            RestoredLeReignTitles.BaoThai => new("保泰", 1720, 1729),
            RestoredLeReignTitles.VinhKhanh => new("永庆", 1729, 1732),
            RestoredLeReignTitles.LongDuc => new("龙德", 1732, 1735),
            RestoredLeReignTitles.VinhHuu => new("永佑", 1735, 1740),
            RestoredLeReignTitles.CanhHung => new("景兴", 1740, 1786),
            RestoredLeReignTitles.ChieuThong => new("昭统", 1787, 1789),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Tây Sơn dynasty.
    /// </summary>
    public class TaySonInfo : BaseVietnameseDynastyInfo<TaySonReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaySonInfo"/> class.
        /// </summary>
        internal TaySonInfo() : base("Nhà Tây Sơn", "西山朝", "Tay Son", "大越", 1778, 1802, [VietnamesePeriods.Independence, ChinesePeriods.Qing]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(TaySonReignTitles key) => key switch
        {
            TaySonReignTitles.ThaiDuc => new("泰德", 1778, 1793),
            TaySonReignTitles.QuangTrung => new("光中", 1788, 1792),
            TaySonReignTitles.CanhThinh => new("景盛", 1793, 1801),
            TaySonReignTitles.BaoHung => new("宝兴", 1801, 1802),
            _ => null,
        };
    }

    /// <summary>
    /// Provides information about the Nguyễn dynasty.
    /// </summary>
    /// <remarks>The official name changed during this dynasty.</remarks>
    public class NguyenInfo : BaseVietnameseDynastyInfo<NguyenReignTitles>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NguyenInfo"/> class.
        /// </summary>
        internal NguyenInfo() : base("Nhà Nguyễn", "阮朝", "Nguyen", "大南", 1802, 1945, [VietnamesePeriods.Independence, ChinesePeriods.Qing]) { }

        /// <inheritdoc />
        protected override ReignTitleInfo? CreateReignTitle(NguyenReignTitles key) => key switch
        {
            NguyenReignTitles.GiaLong => new("嘉隆", 1802, 1820),
            NguyenReignTitles.MinhMang => new("明命", 1820, 1841),
            NguyenReignTitles.ThieuTri => new("绍治", 1841, 1848),
            NguyenReignTitles.TuDuc => new("嗣德", 1848, 1884),
            NguyenReignTitles.KienPhuc => new("建福", 1884, 1885),
            NguyenReignTitles.HamNghi => new("咸宜", 1885, 1885),
            NguyenReignTitles.DongKhanh => new("同庆", 1885, 1889),
            NguyenReignTitles.ThanhThai => new("成泰", 1889, 1907),
            NguyenReignTitles.DuyTan => new("维新", 1907, 1916),
            NguyenReignTitles.KhaiDinh => new("启定", 1916, 1926),
            NguyenReignTitles.BaoDai => new("保大", 1926, 1945),
            _ => null,
        };
    }
}
