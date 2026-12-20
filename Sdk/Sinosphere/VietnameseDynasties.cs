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
        internal EarlyLyInfo() : base("Nhà Tiền Lý", "前李朝", "Early Ly", "万春", 544, 602, [VietnamesePeriods.NorthernDomination, ImperialChinaPeriods.NorthernAndSouthern, ImperialChinaPeriods.Sui]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<EarlyLyReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "天德" or "tiande" or "thienduc" => EarlyLyReignTitles.ThienDuc,
                _ => throw CreateOutOfReignTitleException<EarlyLyReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<EarlyLyReignTitles>? CreateReignTitle(EarlyLyReignTitles key) => key switch
        {
            EarlyLyReignTitles.ThienDuc => new(key, "天德", 544, 548),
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
        internal DinhInfo() : base("Nhà Đinh", "丁朝", "Dinh", "大瞿越", 968, 980, [VietnamesePeriods.Independence, ImperialChinaPeriods.FiveDynastiesAndTenKingdoms, ImperialChinaPeriods.SongAndContemporaries]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<DinhReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "太平" or "taiping" or "thaibinh" => DinhReignTitles.ThaiBinh,
                _ => throw CreateOutOfReignTitleException<DinhReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<DinhReignTitles>? CreateReignTitle(DinhReignTitles key) => key switch
        {
            DinhReignTitles.ThaiBinh => new(key, "太平", 970, 980),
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
        internal EarlyLeInfo() : base("Nhà Tiền Lê", "前黎朝", "Early Le", "大瞿越", 980, 1009, [VietnamesePeriods.Independence, ImperialChinaPeriods.SongAndContemporaries]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<EarlyLeReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "天福" or "tianfu" or "thienphuc" => EarlyLeReignTitles.ThienPhuc,
                "兴统" or "xingtong" or "hungthong" => EarlyLeReignTitles.HungThong,
                "应天" or "yingtian" or "ungthien" => EarlyLeReignTitles.UngThien,
                "景瑞" or "jingrui" or "canhthuy" => EarlyLeReignTitles.CanhThuy,
                _ => throw CreateOutOfReignTitleException<EarlyLeReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<EarlyLeReignTitles>? CreateReignTitle(EarlyLeReignTitles key) => key switch
        {
            EarlyLeReignTitles.ThienPhuc => new(key, "天福", 980, 988),
            EarlyLeReignTitles.HungThong => new(key, "兴统", 989, 993),
            EarlyLeReignTitles.UngThien => new(key, "应天", 994, 1007),
            EarlyLeReignTitles.CanhThuy => new(key, "景瑞", 1008, 1009),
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
        internal LyInfo() : base("Nhà Lý", "李朝", "Ly", "大越", 1009, 1225, [VietnamesePeriods.Independence, ImperialChinaPeriods.SongAndContemporaries]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<LyReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "顺天" or "shuntian" or "thuanthien" => LyReignTitles.ThuanThien,
                "天成" or "tiancheng" or "thienthanh" => LyReignTitles.ThienThanh,
                "通瑞" or "tongrui" or "thongthuy" => LyReignTitles.ThongThuy,
                "乾符有道" or "qianfuyoudao" or "canphuhuudao" => LyReignTitles.CanPhuHuuDao,
                "明道" or "mingdao" or "minhdao" => LyReignTitles.MinhDao,
                "天感圣武" or "tianganshengwu" or "thiencamthanhvu" => LyReignTitles.ThienCamThanhVu,
                "崇兴大宝" or "chongxingdabao" or "sunghungdaibao" => LyReignTitles.SungHungDaiBao,
                "龙瑞太平" or "longruitaiping" or "longthuythaibinh" => LyReignTitles.LongThuyThaiBinh,
                "彰圣嘉庆" or "zhangshengjiaqing" or "chuongthanhgiakhanh" => LyReignTitles.ChuongThanhGiaKhanh,
                "龙章天嗣" or "longzhangtiansi" or "longchuongthientu" => LyReignTitles.LongChuongThienTu,
                "天贶宝象" or "tiankuangbaoxiang" or "thienhuongbaotuong" => LyReignTitles.ThienHuongBaoTuong,
                "神武" or "shenwu" or "thanvu" => LyReignTitles.ThanVu,
                "太宁" or "taining" or "thaininh" => LyReignTitles.ThaiNinh,
                "英武昭胜" or "yingwuzhaosheng" or "anhvuchieuthang" => LyReignTitles.AnhVuChieuThang,
                "广祐" or "guangyou" or "quanghuu" => LyReignTitles.QuangHuu,
                "会丰" or "huifeng" or "hoiphong" => LyReignTitles.HoiPhong,
                "龙符元化" or "longfuyuanhua" or "longphunguyenhoa" => LyReignTitles.LongPhuNguyenHoa,
                "会祥大庆" or "huixiangdaqing" or "hoituongdaikhanh" => LyReignTitles.HoiTuongDaiKhanh,
                "天符睿武" or "tianfuruiwu" or "thienphuduevu" => LyReignTitles.ThienPhuDueVu,
                "天符庆寿" or "tianfuqingshou" or "thienphukhanhtho" => LyReignTitles.ThienPhuKhanhTho,
                "天顺" or "tianshun" or "thienthuan" => LyReignTitles.ThienThuan,
                "天彰宝嗣" or "tianzhangbaosi" or "thienchuongbaotu" => LyReignTitles.ThienChuongBaoTu,
                "绍明" or "shaoming" or "thieuminh" => LyReignTitles.ThieuMinh,
                "大定" or "dading" or "daidinh" => LyReignTitles.DaiDinh,
                "政隆宝应" or "zhenglongbaoying" or "chinhlongbaoung" => LyReignTitles.ChinhLongBaoUng,
                "天感至宝" or "tianganzhibao" or "thiencamchibao" => LyReignTitles.ThienCamChiBao,
                "贞符" or "zhenfu" or "trinhphu" => LyReignTitles.TrinhPhu,
                "天资嘉瑞" or "tianzijiarui" or "thientugiathuy" => LyReignTitles.ThienTuGiaThuy,
                "天嘉宝祐" or "tianjiabaoyou" or "thiengiabaohuu" => LyReignTitles.ThienGiaBaoHuu,
                "治平龙应" or "zhipinglongying" or "tribinhlongung" => LyReignTitles.TriBinhLongUng,
                "建嘉" or "jianjia" or "kiengia" => LyReignTitles.KienGia,
                "乾宁" or "qianning" or "canninh" => LyReignTitles.CanNinh,
                "天彰有道" or "tianzhangyoudao" or "thienchuonghuudao" => LyReignTitles.ThienChuongHuuDao,
                _ => throw CreateOutOfReignTitleException<LyReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LyReignTitles>? CreateReignTitle(LyReignTitles key) => key switch
        {
            LyReignTitles.ThuanThien => new(key, "顺天", 1010, 1028),
            LyReignTitles.ThienThanh => new(key, "天成", 1028, 1034),
            LyReignTitles.ThongThuy => new(key, "通瑞", 1034, 1039),
            LyReignTitles.CanPhuHuuDao => new(key, "乾符有道", 1039, 1042),
            LyReignTitles.MinhDao => new(key, "明道", 1042, 1044),
            LyReignTitles.ThienCamThanhVu => new(key, "天感圣武", 1044, 1049),
            LyReignTitles.SungHungDaiBao => new(key, "崇兴大宝", 1049, 1054),
            LyReignTitles.LongThuyThaiBinh => new(key, "龙瑞太平", 1054, 1058),
            LyReignTitles.ChuongThanhGiaKhanh => new(key, "彰圣嘉庆", 1059, 1066),
            LyReignTitles.LongChuongThienTu => new(key, "龙章天嗣", 1066, 1068),
            LyReignTitles.ThienHuongBaoTuong => new(key, "天贶宝象", 1068, 1069),
            LyReignTitles.ThanVu => new(key, "神武", 1069, 1072),
            LyReignTitles.ThaiNinh => new(key, "太宁", 1072, 1076),
            LyReignTitles.AnhVuChieuThang => new(key, "英武昭胜", 1076, 1085),
            LyReignTitles.QuangHuu => new(key, "广祐", 1085, 1092),
            LyReignTitles.HoiPhong => new(key, "会丰", 1092, 1100),
            LyReignTitles.LongPhuNguyenHoa => new(key, "龙符元化", 1101, 1109),
            LyReignTitles.HoiTuongDaiKhanh => new(key, "会祥大庆", 1110, 1119),
            LyReignTitles.ThienPhuDueVu => new(key, "天符睿武", 1120, 1126),
            LyReignTitles.ThienPhuKhanhTho => new(key, "天符庆寿", 1127, 1127),
            LyReignTitles.ThienThuan => new(key, "天顺", 1128, 1132),
            LyReignTitles.ThienChuongBaoTu => new(key, "天彰宝嗣", 1133, 1138),
            LyReignTitles.ThieuMinh => new(key, "绍明", 1138, 1140),
            LyReignTitles.DaiDinh => new(key, "大定", 1140, 1162),
            LyReignTitles.ChinhLongBaoUng => new(key, "政隆宝应", 1163, 1174),
            LyReignTitles.ThienCamChiBao => new(key, "天感至宝", 1174, 1175),
            LyReignTitles.TrinhPhu => new(key, "贞符", 1176, 1186),
            LyReignTitles.ThienTuGiaThuy => new(key, "天资嘉瑞", 1186, 1202),
            LyReignTitles.ThienGiaBaoHuu => new(key, "天嘉宝祐", 1202, 1205),
            LyReignTitles.TriBinhLongUng => new(key, "治平龙应", 1205, 1210),
            LyReignTitles.KienGia => new(key, "建嘉", 1211, 1224),
            LyReignTitles.CanNinh => new(key, "乾宁", 1214, 1216),
            LyReignTitles.ThienChuongHuuDao => new(key, "天彰有道", 1224, 1225),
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
        internal TranInfo() : base("Nhà Trần", "陈朝", "Tran", "大越", 1225, 1400, [VietnamesePeriods.Independence, ImperialChinaPeriods.SongAndContemporaries, ImperialChinaPeriods.Yuan, ImperialChinaPeriods.Ming]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<TranReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "建中" or "jianzhong" or "kientrung" => TranReignTitles.KienTrung,
                "天应政平" or "tianyingzhengping" or "thienungchinhbinh" => TranReignTitles.ThienUngChinhBinh,
                "元丰" or "yuanfeng" or "nguyenphong" => TranReignTitles.NguyenPhong,
                "绍隆" or "shaolong" or "thieulong" => TranReignTitles.ThieuLong,
                "宝符" or "baofu" or "baophu" => TranReignTitles.BaoPhu,
                "绍宝" or "shaobao" or "thieubao" => TranReignTitles.ThieuBao,
                "重兴" or "zhongxing" or "trunghung" => TranReignTitles.TrungHung,
                "兴隆" or "xinglong" or "hunglong" => TranReignTitles.HungLong,
                "大庆" or "daqing" or "daikhanh" => TranReignTitles.DaiKhanh,
                "开泰" or "kaitai" or "khaithai" => TranReignTitles.KhaiThai,
                "开祐" or "kaiyou" or "khaihuu" => TranReignTitles.KhaiHuu,
                "绍丰" or "shaofeng" or "thieuphong" => TranReignTitles.ThieuPhong,
                "大治" or "dazhi" or "daitri" => TranReignTitles.DaiTri,
                "大定" or "dading" or "daidinh" => TranReignTitles.DaiDinh,
                "绍庆" or "shaoqing" or "thieukhanh" => TranReignTitles.ThieuKhanh,
                "隆庆" or "longqing" or "longkhanh" => TranReignTitles.LongKhanh,
                "昌符" or "changfu" or "xuongphu" => TranReignTitles.XuongPhu,
                "光泰" or "guangtai" or "quangthai" => TranReignTitles.QuangThai,
                "建新" or "jianxin" or "kientan" => TranReignTitles.KienTan,
                _ => throw CreateOutOfReignTitleException<TranReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<TranReignTitles>? CreateReignTitle(TranReignTitles key) => key switch
        {
            TranReignTitles.KienTrung => new(key, "建中", 1225, 1232),
            TranReignTitles.ThienUngChinhBinh => new(key, "天应政平", 1232, 1251),
            TranReignTitles.NguyenPhong => new(key, "元丰", 1251, 1258),
            TranReignTitles.ThieuLong => new(key, "绍隆", 1258, 1272),
            TranReignTitles.BaoPhu => new(key, "宝符", 1273, 1278),
            TranReignTitles.ThieuBao => new(key, "绍宝", 1279, 1285),
            TranReignTitles.TrungHung => new(key, "重兴", 1285, 1293),
            TranReignTitles.HungLong => new(key, "兴隆", 1293, 1314),
            TranReignTitles.DaiKhanh => new(key, "大庆", 1314, 1323),
            TranReignTitles.KhaiThai => new(key, "开泰", 1324, 1329),
            TranReignTitles.KhaiHuu => new(key, "开祐", 1329, 1341),
            TranReignTitles.ThieuPhong => new(key, "绍丰", 1341, 1357),
            TranReignTitles.DaiTri => new(key, "大治", 1358, 1369),
            TranReignTitles.DaiDinh => new(key, "大定", 1369, 1370),
            TranReignTitles.ThieuKhanh => new(key, "绍庆", 1370, 1372),
            TranReignTitles.LongKhanh => new(key, "隆庆", 1373, 1377),
            TranReignTitles.XuongPhu => new(key, "昌符", 1377, 1388),
            TranReignTitles.QuangThai => new(key, "光泰", 1388, 1398),
            TranReignTitles.KienTan => new(key, "建新", 1398, 1400),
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
        internal HoInfo() : base("Nhà Hồ", "胡朝", "Ho", "大虞", 1400, 1407, [VietnamesePeriods.Independence, ImperialChinaPeriods.Ming]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<HoReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "圣元" or "shengyuan" or "thanhnguyen" => HoReignTitles.ThanhNguyen,
                "绍成" or "shaocheng" or "thieuthanh" => HoReignTitles.ThieuThanh,
                "开大" or "kaida" or "khaidai" => HoReignTitles.KhaiDai,
                _ => throw CreateOutOfReignTitleException<HoReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<HoReignTitles>? CreateReignTitle(HoReignTitles key) => key switch
        {
            HoReignTitles.ThanhNguyen => new(key, "圣元", 1400, 1400),
            HoReignTitles.ThieuThanh => new(key, "绍成", 1401, 1402),
            HoReignTitles.KhaiDai => new(key, "开大", 1403, 1407),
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
        internal LaterTranInfo() : base("Nhà Hậu Trần", "后陈朝", "Later Tran", "大越", 1407, 1413, [VietnamesePeriods.Independence, ImperialChinaPeriods.Ming]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<LaterTranReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "兴庆" or "xingqing" or "hungkhanh" => LaterTranReignTitles.HungKhanh,
                "重光" or "zhongguang" or "trungquang" => LaterTranReignTitles.TrungQuang,
                _ => throw CreateOutOfReignTitleException<LaterTranReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<LaterTranReignTitles>? CreateReignTitle(LaterTranReignTitles key) => key switch
        {
            LaterTranReignTitles.HungKhanh => new(key, "兴庆", 1407, 1409),
            LaterTranReignTitles.TrungQuang => new(key, "重光", 1409, 1413),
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
        internal PrimitiveLeInfo() : base("Nhà Lê sơ", "初黎朝", "Initial Le", "大越", 1428, 1527, [VietnamesePeriods.Independence, ImperialChinaPeriods.Ming]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<PrimitiveLeReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "顺天" or "shuntian" or "thuanthien" => PrimitiveLeReignTitles.ThuanThien,
                "绍平" or "shaoping" or "thieubinh" => PrimitiveLeReignTitles.ThieuBinh,
                "大宝" or "dabao" or "daibao" => PrimitiveLeReignTitles.DaiBao,
                "大和" or "dahe" or "daihoa" => PrimitiveLeReignTitles.DaiHoa,
                "延宁" or "yanning" or "dienninh" => PrimitiveLeReignTitles.DienNinh,
                "天兴" or "tianxing" or "thienhung" => PrimitiveLeReignTitles.ThienHung,
                "光顺" or "guangshun" or "quangthuan" => PrimitiveLeReignTitles.QuangThuan,
                "洪德" or "hongde" or "hongduc" => PrimitiveLeReignTitles.HongDuc,
                "景统" or "jingtong" or "canhthong" => PrimitiveLeReignTitles.CanhThong,
                "泰贞" or "taizhen" or "thaitrinh" => PrimitiveLeReignTitles.ThaiTrinh,
                "端庆" or "duanqing" or "doankhanh" => PrimitiveLeReignTitles.DoanKhanh,
                "洪顺" or "hongshun" or "hongthuan" => PrimitiveLeReignTitles.HongThuan,
                "光绍" or "guangshao" or "quangthieu" => PrimitiveLeReignTitles.QuangThieu,
                "统元" or "tongyuan" or "thongnguyen" => PrimitiveLeReignTitles.ThongNguyen,
                _ => throw CreateOutOfReignTitleException<PrimitiveLeReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<PrimitiveLeReignTitles>? CreateReignTitle(PrimitiveLeReignTitles key) => key switch
        {
            PrimitiveLeReignTitles.ThuanThien => new(key, "顺天", 1428, 1433),
            PrimitiveLeReignTitles.ThieuBinh => new(key, "绍平", 1434, 1439),
            PrimitiveLeReignTitles.DaiBao => new(key, "大宝", 1440, 1442),
            PrimitiveLeReignTitles.DaiHoa => new(key, "大和", 1443, 1453),
            PrimitiveLeReignTitles.DienNinh => new(key, "延宁", 1454, 1459),
            PrimitiveLeReignTitles.ThienHung => new(key, "天兴", 1459, 1460),
            PrimitiveLeReignTitles.QuangThuan => new(key, "光顺", 1460, 1469),
            PrimitiveLeReignTitles.HongDuc => new(key, "洪德", 1470, 1497),
            PrimitiveLeReignTitles.CanhThong => new(key, "景统", 1498, 1504),
            PrimitiveLeReignTitles.ThaiTrinh => new(key, "泰贞", 1504, 1504),
            PrimitiveLeReignTitles.DoanKhanh => new(key, "端庆", 1505, 1509),
            PrimitiveLeReignTitles.HongThuan => new(key, "洪顺", 1509, 1516),
            PrimitiveLeReignTitles.QuangThieu => new(key, "光绍", 1516, 1522),
            PrimitiveLeReignTitles.ThongNguyen => new(key, "统元", 1522, 1527),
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
        internal MacInfo() : base("Nhà Mạc", "莫朝", "Mac", "大越", 1527, 1592, [VietnamesePeriods.Independence, ImperialChinaPeriods.Ming]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<MacReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "明德" or "mingde" or "minhduc" => MacReignTitles.MinhDuc,
                "大正" or "dazheng" or "daichinh" => MacReignTitles.DaiChinh,
                "广和" or "guanghe" or "quanghoa" => MacReignTitles.QuangHoa,
                "永定" or "yongding" or "vinhdinh" => MacReignTitles.VinhDinh,
                "景历" or "jingli" or "canhlich" => MacReignTitles.CanhLich,
                "光宝" or "guangbao" or "quangbao" => MacReignTitles.QuangBao,
                "淳福" or "chunfu" or "thuanphuc" => MacReignTitles.ThuanPhuc,
                "崇康" or "chongkang" or "sungkhang" => MacReignTitles.SungKhang,
                "延成" or "yancheng" or "dienthanh" => MacReignTitles.DienThanh,
                "端泰" or "duantai" or "doanthai" => MacReignTitles.DoanThai,
                "兴治" or "xingzhi" or "hungtri" => MacReignTitles.HungTri,
                "洪宁" or "hongning" or "hongninh" => MacReignTitles.HongNinh,
                "武安" or "wuan" or "vuan" => MacReignTitles.VuAn,
                _ => throw CreateOutOfReignTitleException<MacReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<MacReignTitles>? CreateReignTitle(MacReignTitles key) => key switch
        {
            MacReignTitles.MinhDuc => new(key, "明德", 1527, 1529),
            MacReignTitles.DaiChinh => new(key, "大正", 1530, 1540),
            MacReignTitles.QuangHoa => new(key, "广和", 1541, 1546),
            MacReignTitles.VinhDinh => new(key, "永定", 1547, 1548),
            MacReignTitles.CanhLich => new(key, "景历", 1548, 1555),
            MacReignTitles.QuangBao => new(key, "光宝", 1555, 1564),
            MacReignTitles.ThuanPhuc => new(key, "淳福", 1565, 1568),
            MacReignTitles.SungKhang => new(key, "崇康", 1568, 1578),
            MacReignTitles.DienThanh => new(key, "延成", 1578, 1585),
            MacReignTitles.DoanThai => new(key, "端泰", 1585, 1588),
            MacReignTitles.HungTri => new(key, "兴治", 1588, 1591),
            MacReignTitles.HongNinh => new(key, "洪宁", 1591, 1592),
            MacReignTitles.VuAn => new(key, "武安", 1592, 1592),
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
        internal RestoredLeInfo() : base("Nhà Lê trung hưng", "黎中兴朝", "Restored Le", "大越", 1533, 1789, [VietnamesePeriods.Independence, ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<RestoredLeReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "元和" or "yuanhe" or "nguyenhoa" => RestoredLeReignTitles.NguyenHoa,
                "顺平" or "shunping" or "thuanbinh" => RestoredLeReignTitles.ThuanBinh,
                "天祐" or "tianyou" or "thienhuu" => RestoredLeReignTitles.ThienHuu,
                "正治" or "zhengzhi" or "chinhtri" => RestoredLeReignTitles.ChinhTri,
                "洪福" or "hongfu" or "hongphuc" => RestoredLeReignTitles.HongPhuc,
                "嘉泰" or "jiatai" or "giathai" => RestoredLeReignTitles.GiaThai,
                "光兴" or "guangxing" or "quanghung" => RestoredLeReignTitles.QuangHung,
                "慎德" or "shende" or "thanduc" => RestoredLeReignTitles.ThanDuc,
                "弘定" or "hongding" or "hoangdinh" => RestoredLeReignTitles.HoangDinh,
                "永祚" or "yongzuo" or "vinhto" => RestoredLeReignTitles.VinhTo,
                "德隆" or "delong" or "duclong" => RestoredLeReignTitles.DucLong,
                "阳和" or "yanghe" or "duonghoa" => RestoredLeReignTitles.DuongHoa,
                "福泰" or "futai" or "phucthai" => RestoredLeReignTitles.PhucThai,
                "庆德" or "qingde" or "khanhduc" => RestoredLeReignTitles.KhanhDuc,
                "盛德" or "shengde" or "thinhduc" => RestoredLeReignTitles.ThinhDuc,
                "永寿" or "yongshou" or "vinhtho" => RestoredLeReignTitles.VinhTho,
                "万庆" or "wanqing" or "vankhanh" => RestoredLeReignTitles.VanKhanh,
                "景治" or "jingzhi" or "canhtri" => RestoredLeReignTitles.CanhTri,
                "阳德" or "yangde" or "duongduc" => RestoredLeReignTitles.DuongDuc,
                "德元" or "deyuan" or "ducnguyen" => RestoredLeReignTitles.DucNguyen,
                "永治" or "yongzhi" or "vinhtri" => RestoredLeReignTitles.VinhTri,
                "正和" or "zhenghe" or "chinhhoa" => RestoredLeReignTitles.ChinhHoa,
                "永盛" or "yongsheng" or "vinhthinh" => RestoredLeReignTitles.VinhThinh,
                "保泰" or "baotai" or "baothai" => RestoredLeReignTitles.BaoThai,
                "永庆" or "yongqing" or "vinhkhanh" => RestoredLeReignTitles.VinhKhanh,
                "龙德" or "longde" or "longduc" => RestoredLeReignTitles.LongDuc,
                "永佑" or "yongyou" or "vinhhuu" => RestoredLeReignTitles.VinhHuu,
                "景兴" or "jingxing" or "canhhung" => RestoredLeReignTitles.CanhHung,
                "昭统" or "zhaotong" or "chieuthong" => RestoredLeReignTitles.ChieuThong,
                _ => throw CreateOutOfReignTitleException<RestoredLeReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<RestoredLeReignTitles>? CreateReignTitle(RestoredLeReignTitles key) => key switch
        {
            RestoredLeReignTitles.NguyenHoa => new(key, "元和", 1533, 1548),
            RestoredLeReignTitles.ThuanBinh => new(key, "顺平", 1549, 1556),
            RestoredLeReignTitles.ThienHuu => new(key, "天祐", 1557, 1557),
            RestoredLeReignTitles.ChinhTri => new(key, "正治", 1558, 1571),
            RestoredLeReignTitles.HongPhuc => new(key, "洪福", 1572, 1572),
            RestoredLeReignTitles.GiaThai => new(key, "嘉泰", 1573, 1577),
            RestoredLeReignTitles.QuangHung => new(key, "光兴", 1578, 1599),
            RestoredLeReignTitles.ThanDuc => new(key, "慎德", 1600, 1600),
            RestoredLeReignTitles.HoangDinh => new(key, "弘定", 1600, 1619),
            RestoredLeReignTitles.VinhTo => new(key, "永祚", 1619, 1629),
            RestoredLeReignTitles.DucLong => new(key, "德隆", 1629, 1635),
            RestoredLeReignTitles.DuongHoa => new(key, "阳和", 1635, 1643),
            RestoredLeReignTitles.PhucThai => new(key, "福泰", 1643, 1649),
            RestoredLeReignTitles.KhanhDuc => new(key, "庆德", 1649, 1653),
            RestoredLeReignTitles.ThinhDuc => new(key, "盛德", 1653, 1658),
            RestoredLeReignTitles.VinhTho => new(key, "永寿", 1658, 1662),
            RestoredLeReignTitles.VanKhanh => new(key, "万庆", 1662, 1662),
            RestoredLeReignTitles.CanhTri => new(key, "景治", 1663, 1671),
            RestoredLeReignTitles.DuongDuc => new(key, "阳德", 1672, 1674),
            RestoredLeReignTitles.DucNguyen => new(key, "德元", 1674, 1675),
            RestoredLeReignTitles.VinhTri => new(key, "永治", 1676, 1680),
            RestoredLeReignTitles.ChinhHoa => new(key, "正和", 1680, 1705),
            RestoredLeReignTitles.VinhThinh => new(key, "永盛", 1705, 1720),
            RestoredLeReignTitles.BaoThai => new(key, "保泰", 1720, 1729),
            RestoredLeReignTitles.VinhKhanh => new(key, "永庆", 1729, 1732),
            RestoredLeReignTitles.LongDuc => new(key, "龙德", 1732, 1735),
            RestoredLeReignTitles.VinhHuu => new(key, "永佑", 1735, 1740),
            RestoredLeReignTitles.CanhHung => new(key, "景兴", 1740, 1786),
            RestoredLeReignTitles.ChieuThong => new(key, "昭统", 1787, 1789),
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
        internal TaySonInfo() : base("Nhà Tây Sơn", "西山朝", "Tay Son", "大越", 1778, 1802, [VietnamesePeriods.Independence, ImperialChinaPeriods.Qing]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<TaySonReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "泰德" or "taide" or "thaiduc" => TaySonReignTitles.ThaiDuc,
                "光中" or "guangzhong" or "quangtrung" => TaySonReignTitles.QuangTrung,
                "景盛" or "jingsheng" or "canhthinh" => TaySonReignTitles.CanhThinh,
                "宝兴" or "baoxing" or "baohung" => TaySonReignTitles.BaoHung,
                _ => throw CreateOutOfReignTitleException<TaySonReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<TaySonReignTitles>? CreateReignTitle(TaySonReignTitles key) => key switch
        {
            TaySonReignTitles.ThaiDuc => new(key, "泰德", 1778, 1793),
            TaySonReignTitles.QuangTrung => new(key, "光中", 1788, 1792),
            TaySonReignTitles.CanhThinh => new(key, "景盛", 1793, 1801),
            TaySonReignTitles.BaoHung => new(key, "宝兴", 1801, 1802),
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
        internal NguyenInfo() : base("Nhà Nguyễn", "阮朝", "Nguyen", "大南", 1802, 1945, [VietnamesePeriods.Independence, ImperialChinaPeriods.Qing, PostImperialChinaPeriods.Republican]) { }

        /// <inheritdoc />
        public override ReignTitleInfo<NguyenReignTitles> GetReignTitle(string title)
            => GetReignTitle(NormalizeVietnameseReignTitle(title) switch
            {
                "嘉隆" or "jialong" or "gialong" => NguyenReignTitles.GiaLong,
                "明命" or "mingming" or "minhmang" => NguyenReignTitles.MinhMang,
                "绍治" or "shaozhi" or "thieutri" => NguyenReignTitles.ThieuTri,
                "嗣德" or "side" or "tuduc" => NguyenReignTitles.TuDuc,
                "建福" or "jianfu" or "kienphuc" => NguyenReignTitles.KienPhuc,
                "咸宜" or "xianyi" or "hamnghi" => NguyenReignTitles.HamNghi,
                "同庆" or "tongqing" or "dongkhanh" => NguyenReignTitles.DongKhanh,
                "成泰" or "chengtai" or "thanhthai" => NguyenReignTitles.ThanhThai,
                "维新" or "weixin" or "duytan" => NguyenReignTitles.DuyTan,
                "启定" or "qiding" or "khaidinh" => NguyenReignTitles.KhaiDinh,
                "保大" or "baoda" or "baodai" => NguyenReignTitles.BaoDai,
                _ => throw CreateOutOfReignTitleException<NguyenReignTitles>(title)
            });

        /// <inheritdoc />
        protected override ReignTitleInfo<NguyenReignTitles>? CreateReignTitle(NguyenReignTitles key) => key switch
        {
            NguyenReignTitles.GiaLong => new(key, "嘉隆", 1802, 1820),
            NguyenReignTitles.MinhMang => new(key, "明命", 1820, 1841),
            NguyenReignTitles.ThieuTri => new(key, "绍治", 1841, 1848),
            NguyenReignTitles.TuDuc => new(key, "嗣德", 1848, 1884),
            NguyenReignTitles.KienPhuc => new(key, "建福", 1884, 1885),
            NguyenReignTitles.HamNghi => new(key, "咸宜", 1885, 1885),
            NguyenReignTitles.DongKhanh => new(key, "同庆", 1885, 1889),
            NguyenReignTitles.ThanhThai => new(key, "成泰", 1889, 1907),
            NguyenReignTitles.DuyTan => new(key, "维新", 1907, 1916),
            NguyenReignTitles.KhaiDinh => new(key, "启定", 1916, 1926),
            NguyenReignTitles.BaoDai => new(key, "保大", 1926, 1945),
            _ => null,
        };
    }
}
