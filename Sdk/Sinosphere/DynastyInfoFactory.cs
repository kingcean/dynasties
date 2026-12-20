using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Trivial.Collection;
using Trivial.Reflection;

namespace Violty.Globalization;

/// <summary>
/// Provides historical information for dynasties and states.
/// </summary>
public static partial class Dynasties
{
    private static readonly Lock periodsLock = new();
    private static readonly ConcurrentDictionary<SinosphereDynastyNames, SinosphereDynastyInfo> sinosphereDynastyCache = new();

    /// <summary>
    /// Gets the <see cref="WesternHanInfo"/> instance.
    /// </summary>
    public static WesternHanInfo WesternHan => (WesternHanInfo)GetDynasty(SinosphereDynastyNames.WesternHan);

    /// <summary>
    /// Gets the <see cref="XinInfo"/> instance.
    /// </summary>
    public static XinInfo Xin => (XinInfo)GetDynasty(SinosphereDynastyNames.Xin);

    /// <summary>
    /// Gets the <see cref="XuanhanInfo"/> instance.
    /// </summary>
    public static XuanhanInfo GengshiHan => (XuanhanInfo)GetDynasty(SinosphereDynastyNames.GengshiHan);

    /// <summary>
    /// Gets the <see cref="XuanhanInfo"/> instance.
    /// </summary>
    public static XuanhanInfo Xuanhan => GengshiHan;

    /// <summary>
    /// Gets the <see cref="EasternHanInfo"/> instance.
    /// </summary>
    public static EasternHanInfo EasternHan => (EasternHanInfo)GetDynasty(SinosphereDynastyNames.EasternHan);

    /// <summary>
    /// Gets the <see cref="CaoWeiInfo"/> instance.
    /// </summary>
    public static CaoWeiInfo CaoWei => (CaoWeiInfo)GetDynasty(SinosphereDynastyNames.CaoWei);

    /// <summary>
    /// Gets the <see cref="ShuHanInfo"/> instance.
    /// </summary>
    public static ShuHanInfo ShuHan => (ShuHanInfo)GetDynasty(SinosphereDynastyNames.ShuHan);

    /// <summary>
    /// Gets the <see cref="EasternWuInfo"/> instance.
    /// </summary>
    public static EasternWuInfo EasternWu => (EasternWuInfo)GetDynasty(SinosphereDynastyNames.EasternWu);

    /// <summary>
    /// Gets the <see cref="WesternJinInfo"/> instance.
    /// </summary>
    public static WesternJinInfo WesternJin => (WesternJinInfo)GetDynasty(SinosphereDynastyNames.WesternJin);

    /// <summary>
    /// Gets the <see cref="EasternJinInfo"/> instance.
    /// </summary>
    public static EasternJinInfo EasternJin => (EasternJinInfo)GetDynasty(SinosphereDynastyNames.EasternJin);

    /// <summary>
    /// Gets the <see cref="FormerLiangInfo"/> instance.
    /// </summary>
    public static FormerLiangInfo FormerLiang => (FormerLiangInfo)GetDynasty(SinosphereDynastyNames.FormerLiang);

    /// <summary>
    /// Gets the <see cref="LaterLiangInfo"/> instance.
    /// </summary>
    public static LaterLiangInfo LaterLiangOfSixteenKingdoms => (LaterLiangInfo)GetDynasty(SinosphereDynastyNames.LaterLiangOfSixteenKingdoms);

    /// <summary>
    /// Gets the <see cref="LaterLiangInfo"/> instance.
    /// </summary>
    public static LaterLiangInfo LaterLiang => LaterLiangOfSixteenKingdoms;

    /// <summary>
    /// Gets the <see cref="SouthernLiangInfo"/> instance.
    /// </summary>
    public static SouthernLiangInfo SouthernLiang => (SouthernLiangInfo)GetDynasty(SinosphereDynastyNames.SouthernLiang);

    /// <summary>
    /// Gets the <see cref="WesternLiangInfo"/> instance.
    /// </summary>
    public static WesternLiangInfo WesternLiang => (WesternLiangInfo)GetDynasty(SinosphereDynastyNames.WesternLiang);

    /// <summary>
    /// Gets the <see cref="NorthernLiangInfo"/> instance.
    /// </summary>
    public static NorthernLiangInfo NorthernLiang => (NorthernLiangInfo)GetDynasty(SinosphereDynastyNames.NorthernLiang);

    /// <summary>
    /// Gets the <see cref="FormerYanInfo"/> instance.
    /// </summary>
    public static FormerYanInfo FormerYan => (FormerYanInfo)GetDynasty(SinosphereDynastyNames.FormerYan);

    /// <summary>
    /// Gets the <see cref="LaterYanInfo"/> instance.
    /// </summary>
    public static LaterYanInfo LaterYan => (LaterYanInfo)GetDynasty(SinosphereDynastyNames.LaterYan);

    /// <summary>
    /// Gets the <see cref="SouthernYanInfo"/> instance.
    /// </summary>
    public static SouthernYanInfo SouthernYan => (SouthernYanInfo)GetDynasty(SinosphereDynastyNames.SouthernYan);

    /// <summary>
    /// Gets the <see cref="NorthernYanInfo"/> instance.
    /// </summary>
    public static NorthernYanInfo NorthernYan => (NorthernYanInfo)GetDynasty(SinosphereDynastyNames.NorthernYan);

    /// <summary>
    /// Gets the <see cref="FormerQinInfo"/> instance.
    /// </summary>
    public static FormerQinInfo FormerQin => (FormerQinInfo)GetDynasty(SinosphereDynastyNames.FormerQin);

    /// <summary>
    /// Gets the <see cref="LaterQinInfo"/> instance.
    /// </summary>
    public static LaterQinInfo LaterQin => (LaterQinInfo)GetDynasty(SinosphereDynastyNames.LaterQin);

    /// <summary>
    /// Gets the <see cref="WesternQinInfo"/> instance.
    /// </summary>
    public static WesternQinInfo WesternQin => (WesternQinInfo)GetDynasty(SinosphereDynastyNames.WesternQin);

    /// <summary>
    /// Gets the <see cref="FormerZhaoInfo"/> instance.
    /// </summary>
    public static FormerZhaoInfo FormerZhao => (FormerZhaoInfo)GetDynasty(SinosphereDynastyNames.FormerZhao);

    /// <summary>
    /// Gets the <see cref="LaterZhaoInfo"/> instance.
    /// </summary>
    public static LaterZhaoInfo LaterZhao => (LaterZhaoInfo)GetDynasty(SinosphereDynastyNames.LaterZhao);

    /// <summary>
    /// Gets the <see cref="ChengHanInfo"/> instance.
    /// </summary>
    public static ChengHanInfo ChengHan => (ChengHanInfo)GetDynasty(SinosphereDynastyNames.ChengHan);

    /// <summary>
    /// Gets the <see cref="XiaOfSixteenKingdomsInfo"/> instance.
    /// </summary>
    public static XiaOfSixteenKingdomsInfo HelianXia => (XiaOfSixteenKingdomsInfo)GetDynasty(SinosphereDynastyNames.HelianXia);

    /// <summary>
    /// Gets the <see cref="XiaOfSixteenKingdomsInfo"/> instance.
    /// </summary>
    public static XiaOfSixteenKingdomsInfo XiaOfSixteenKingdoms => HelianXia;

    /// <summary>
    /// Gets the <see cref="LiuSongInfo"/> instance.
    /// </summary>
    public static LiuSongInfo LiuSong => (LiuSongInfo)GetDynasty(SinosphereDynastyNames.LiuSong);

    /// <summary>
    /// Gets the <see cref="SouthernQiInfo"/> instance.
    /// </summary>
    public static SouthernQiInfo SouthernQi => (SouthernQiInfo)GetDynasty(SinosphereDynastyNames.SouthernQi);

    /// <summary>
    /// Gets the <see cref="LiangInfo"/> instance.
    /// </summary>
    public static LiangInfo Liang => (LiangInfo)GetDynasty(SinosphereDynastyNames.Liang);

    /// <summary>
    /// Gets the <see cref="ChenInfo"/> instance.
    /// </summary>
    public static ChenInfo Chen => (ChenInfo)GetDynasty(SinosphereDynastyNames.Chen);

    /// <summary>
    /// Gets the <see cref="NorthernWeiInfo"/> instance.
    /// </summary>
    public static NorthernWeiInfo NorthernWei => (NorthernWeiInfo)GetDynasty(SinosphereDynastyNames.NorthernWei);

    /// <summary>
    /// Gets the <see cref="EasternWeiInfo"/> instance.
    /// </summary>
    public static EasternWeiInfo EasternWei => (EasternWeiInfo)GetDynasty(SinosphereDynastyNames.EasternWei);

    /// <summary>
    /// Gets the <see cref="WesternWeiInfo"/> instance.
    /// </summary>
    public static WesternWeiInfo WesternWei => (WesternWeiInfo)GetDynasty(SinosphereDynastyNames.WesternWei);

    /// <summary>
    /// Gets the <see cref="NorthernQiInfo"/> instance.
    /// </summary>
    public static NorthernQiInfo NorthernQi => (NorthernQiInfo)GetDynasty(SinosphereDynastyNames.NorthernQi);

    /// <summary>
    /// Gets the <see cref="NorthernZhouInfo"/> instance.
    /// </summary>
    public static NorthernZhouInfo NorthernZhou => (NorthernZhouInfo)GetDynasty(SinosphereDynastyNames.NorthernZhou);

    /// <summary>
    /// Gets the Early Lý dynasty information.
    /// </summary>
    public static EarlyLyInfo EarlyLy => (EarlyLyInfo)GetDynasty(SinosphereDynastyNames.EarlyLy);

    /// <summary>
    /// Gets the <see cref="SuiInfo"/> instance.
    /// </summary>
    public static SuiInfo Sui => (SuiInfo)GetDynasty(SinosphereDynastyNames.Sui);

    /// <summary>
    /// Gets the <see cref="TangInfo"/> instance.
    /// </summary>
    public static TangInfo Tang => (TangInfo)GetDynasty(SinosphereDynastyNames.Tang);

    /// <summary>
    /// Gets the <see cref="WuZhouInfo"/> instance.
    /// </summary>
    public static WuZhouInfo WuZhou => (WuZhouInfo)GetDynasty(SinosphereDynastyNames.WuZhou);

    /// <summary>
    /// Gets the <see cref="LaterLiangOfFiveDynastiesInfo"/> instance.
    /// </summary>
    public static LaterLiangOfFiveDynastiesInfo LaterLiangOfFiveDynasties => (LaterLiangOfFiveDynastiesInfo)GetDynasty(SinosphereDynastyNames.LaterLiang);

    /// <summary>
    /// Gets the <see cref="LaterTangInfo"/> instance.
    /// </summary>
    public static LaterTangInfo LaterTang => (LaterTangInfo)GetDynasty(SinosphereDynastyNames.LaterTang);

    /// <summary>
    /// Gets the <see cref="LaterJinOfFiveDynastiesInfo"/> instance.
    /// </summary>
    public static LaterJinOfFiveDynastiesInfo LaterJinOfFiveDynasties => (LaterJinOfFiveDynastiesInfo)GetDynasty(SinosphereDynastyNames.LaterJinOfFiveDynasties);

    /// <summary>
    /// Gets the <see cref="LaterHanInfo"/> instance.
    /// </summary>
    public static LaterHanInfo LaterHan => (LaterHanInfo)GetDynasty(SinosphereDynastyNames.LaterHan);

    /// <summary>
    /// Gets the <see cref="LaterZhouInfo"/> instance.
    /// </summary>
    public static LaterZhouInfo LaterZhou => (LaterZhouInfo)GetDynasty(SinosphereDynastyNames.LaterZhou);

    /// <summary>
    /// Gets the <see cref="WuOfTenKingdomsInfo"/> instance.
    /// </summary>
    public static WuOfTenKingdomsInfo YangWu => (WuOfTenKingdomsInfo)GetDynasty(SinosphereDynastyNames.YangWu);

    /// <summary>
    /// Gets the <see cref="WuOfTenKingdomsInfo"/> instance.
    /// </summary>
    public static WuOfTenKingdomsInfo WuOfTenKingdoms => YangWu;

    /// <summary>
    /// Gets the <see cref="SouthernTangInfo"/> instance.
    /// </summary>
    public static SouthernTangInfo SouthernTang => (SouthernTangInfo)GetDynasty(SinosphereDynastyNames.SouthernTang);

    /// <summary>
    /// Gets the <see cref="FormerShuInfo"/> instance.
    /// </summary>
    public static FormerShuInfo FormerShu => (FormerShuInfo)GetDynasty(SinosphereDynastyNames.FormerShu);

    /// <summary>
    /// Gets the <see cref="LaterShuInfo"/> instance.
    /// </summary>
    public static LaterShuInfo LaterShu => (LaterShuInfo)GetDynasty(SinosphereDynastyNames.LaterShu);

    /// <summary>
    /// Gets the <see cref="WuyueInfo"/> instance.
    /// </summary>
    public static WuyueInfo Wuyue => (WuyueInfo)GetDynasty(SinosphereDynastyNames.Wuyue);

    /// <summary>
    /// Gets the <see cref="MinInfo"/> instance.
    /// </summary>
    public static MinInfo Min => (MinInfo)GetDynasty(SinosphereDynastyNames.Min);

    /// <summary>
    /// Gets the <see cref="SouthernChuInfo"/> instance.
    /// </summary>
    public static SouthernChuInfo Chu => (SouthernChuInfo)GetDynasty(SinosphereDynastyNames.Chu);

    /// <summary>
    /// Gets the <see cref="SouthernChuInfo"/> instance.
    /// </summary>
    public static SouthernChuInfo SouthernChu => Chu;

    /// <summary>
    /// Gets the <see cref="SouthernHanInfo"/> instance.
    /// </summary>
    public static SouthernHanInfo SouthernHan => (SouthernHanInfo)GetDynasty(SinosphereDynastyNames.SouthernHan);

    /// <summary>
    /// Gets the <see cref="JingnanInfo"/> instance.
    /// </summary>
    public static JingnanInfo Jingnan => (JingnanInfo)GetDynasty(SinosphereDynastyNames.Jingnan);

    /// <summary>
    /// Gets the <see cref="NorthernHanInfo"/> instance.
    /// </summary>
    public static NorthernHanInfo NorthernHan => (NorthernHanInfo)GetDynasty(SinosphereDynastyNames.NorthernHan);

    /// <summary>
    /// Gets the <see cref="NorthernSongInfo"/> instance.
    /// </summary>
    public static NorthernSongInfo NorthernSong => (NorthernSongInfo)GetDynasty(SinosphereDynastyNames.NorthernSong);

    /// <summary>
    /// Gets the <see cref="SouthernSongInfo"/> instance.
    /// </summary>
    public static SouthernSongInfo SouthernSong => (SouthernSongInfo)GetDynasty(SinosphereDynastyNames.SouthernSong);

    /// <summary>
    /// Gets the <see cref="LiaoInfo"/> instance.
    /// </summary>
    public static LiaoInfo Liao => (LiaoInfo)GetDynasty(SinosphereDynastyNames.Liao);

    /// <summary>
    /// Gets the <see cref="WesternLiaoInfo"/> instance.
    /// </summary>
    public static WesternLiaoInfo WesternLiao => (WesternLiaoInfo)GetDynasty(SinosphereDynastyNames.WesternLiao);

    /// <summary>
    /// Gets the Đinh dynasty information.
    /// </summary>
    public static DinhInfo Dinh => (DinhInfo)GetDynasty(SinosphereDynastyNames.Dinh);

    /// <summary>
    /// Gets the Early Lê dynasty information.
    /// </summary>
    public static EarlyLeInfo EarlyLe => (EarlyLeInfo)GetDynasty(SinosphereDynastyNames.EarlyLe);

    /// <summary>
    /// Gets the Lý dynasty information.
    /// </summary>
    public static LyInfo Ly => (LyInfo)GetDynasty(SinosphereDynastyNames.Ly);

    /// <summary>
    /// Gets the <see cref="WesternXiaInfo"/> instance.
    /// </summary>
    public static WesternXiaInfo WesternXia => (WesternXiaInfo)GetDynasty(SinosphereDynastyNames.WesternXia);

    /// <summary>
    /// Gets the <see cref="JinInfo"/> instance.
    /// </summary>
    public static JinInfo Jin => (JinInfo)GetDynasty(SinosphereDynastyNames.Jin);

    /// <summary>
    /// Gets the Trần dynasty information.
    /// </summary>
    public static TranInfo Tran => (TranInfo)GetDynasty(SinosphereDynastyNames.Tran);

    /// <summary>
    /// Gets the <see cref="YuanInfo"/> instance.
    /// </summary>
    public static YuanInfo Yuan => (YuanInfo)GetDynasty(SinosphereDynastyNames.Yuan);

    /// <summary>
    /// Gets the <see cref="NorthernYuanInfo"/> instance.
    /// </summary>
    public static NorthernYuanInfo NorthernYuan => (NorthernYuanInfo)GetDynasty(SinosphereDynastyNames.NorthernYuan);

    /// <summary>
    /// Gets the <see cref="MingInfo"/> instance.
    /// </summary>
    public static MingInfo Ming => (MingInfo)GetDynasty(SinosphereDynastyNames.Ming);

    /// <summary>
    /// Gets the Hồ dynasty information.
    /// </summary>
    public static HoInfo Ho => (HoInfo)GetDynasty(SinosphereDynastyNames.Ho);

    /// <summary>
    /// Gets the Later Trần dynasty information.
    /// </summary>
    public static LaterTranInfo LaterTran => (LaterTranInfo)GetDynasty(SinosphereDynastyNames.LaterTran);

    /// <summary>
    /// Gets the initial Later Lê dynasty information.
    /// </summary>
    public static PrimitiveLeInfo PrimitiveLe => (PrimitiveLeInfo)GetDynasty(SinosphereDynastyNames.PrimitiveLe);

    /// <summary>
    /// Gets the Mạc dynasty information.
    /// </summary>
    public static MacInfo Mac => (MacInfo)GetDynasty(SinosphereDynastyNames.Mac);

    /// <summary>
    /// Gets the restored Later Lê dynasty information.
    /// </summary>
    public static RestoredLeInfo RestoredLe => (RestoredLeInfo)GetDynasty(SinosphereDynastyNames.RestoredLe);

    /// <summary>
    /// Gets the <see cref="LaterJinInfo"/> instance.
    /// </summary>
    public static LaterJinInfo LaterJin => (LaterJinInfo)GetDynasty(SinosphereDynastyNames.LaterJin);

    /// <summary>
    /// Gets the <see cref="QingInfo"/> instance.
    /// </summary>
    public static QingInfo Qing => (QingInfo)GetDynasty(SinosphereDynastyNames.Qing);

    /// <summary>
    /// Gets the Tây Sơn dynasty information.
    /// </summary>
    public static TaySonInfo TaySon => (TaySonInfo)GetDynasty(SinosphereDynastyNames.TaySon);

    /// <summary>
    /// Gets the Nguyễn dynasty information.
    /// </summary>
    public static NguyenInfo Nguyen => (NguyenInfo)GetDynasty(SinosphereDynastyNames.Nguyen);

    /// <summary>
    /// Gets the historical names, years, and periods for the specified dynasty or state.
    /// </summary>
    /// <param name="name">The dynasty or state to look up.</param>
    /// <returns>The historical information for <paramref name="name"/>.</returns>
    /// <exception cref="NotSupportedException"><paramref name="name"/> is not a supported dynasty or state.</exception>
    /// <remarks>Years follow common historical conventions and may differ between sources. A single official name cannot represent every change of name during a state's history.</remarks>
    public static SinosphereDynastyInfo GetDynasty(this SinosphereDynastyNames name)
        => sinosphereDynastyCache.GetOrAdd(name, CreateSinosphereDynasty);

    private static SinosphereDynastyInfo CreateSinosphereDynasty(SinosphereDynastyNames name)
    {
        return name switch
            {
                SinosphereDynastyNames.Shun => new SinosphereDynastyInfo("舜", "Shun", "虞", -2255, -2205, []),
                SinosphereDynastyNames.Xia => new SinosphereDynastyInfo("夏", "Xia", "夏", -2070, -1600, [ImperialChinaPeriods.Xia]),
                SinosphereDynastyNames.Shang => new SinosphereDynastyInfo("商", "Shang", "商", -1600, -1046, [ImperialChinaPeriods.Shang]),
                SinosphereDynastyNames.GijaJoseon => new KoreanDynastyInfo("기자조선", "箕子朝鲜", "Gija Joseon", "朝鲜", -1122, -194, [KoreanPeriods.EarlyStates]),
                SinosphereDynastyNames.WesternZhou => new SinosphereDynastyInfo("西周", "Western Zhou", "周", -1046, -771, [ImperialChinaPeriods.Zhou]),
                SinosphereDynastyNames.EasternZhou => new SinosphereDynastyInfo("东周", "Eastern Zhou", "周", -770, -256, [ImperialChinaPeriods.Zhou]),
                SinosphereDynastyNames.Qin => new SinosphereDynastyInfo("秦", "Qin", "秦", -221, -206, [ImperialChinaPeriods.Qin]),
                SinosphereDynastyNames.ZhangChu => new SinosphereDynastyInfo("张楚", "Zhang Chu", "楚", -209, -208, [ImperialChinaPeriods.Qin]),
                SinosphereDynastyNames.WesternChu => new SinosphereDynastyInfo("西楚", "Western Chu", "楚", -206, -202, [ImperialChinaPeriods.Qin, ImperialChinaPeriods.Han]),
                SinosphereDynastyNames.WesternHan => new WesternHanInfo(),
                SinosphereDynastyNames.Xin => new XinInfo(),
                SinosphereDynastyNames.GengshiHan => new XuanhanInfo(),
                SinosphereDynastyNames.EasternHan => new EasternHanInfo(),
                SinosphereDynastyNames.WimanJoseon => new KoreanDynastyInfo("위만조선", "卫满朝鲜", "Wiman Joseon", "朝鲜", -194, -108, [KoreanPeriods.EarlyStates]),
                SinosphereDynastyNames.Goguryeo => new KoreanDynastyInfo("고구려", "高句丽", "Goguryeo", "高句丽", -37, 668, [KoreanPeriods.ThreeKingdoms]),
                SinosphereDynastyNames.Baekje => new KoreanDynastyInfo("백제", "百济", "Baekje", "百济", -18, 660, [KoreanPeriods.ThreeKingdoms]),
                SinosphereDynastyNames.Silla => new KoreanDynastyInfo("신라", "新罗", "Silla", "新罗", -57, 935, [KoreanPeriods.ThreeKingdoms, KoreanPeriods.NorthernAndSouthernStates]),
                SinosphereDynastyNames.Gaya => new KoreanDynastyInfo("가야", "伽倻", "Gaya Confederacy", "伽倻", 42, 562, [KoreanPeriods.ThreeKingdoms]),
                SinosphereDynastyNames.TrungSisters => new VietnameseDynastyInfo("Hai Bà Trưng", "征氏政权", "Trung sisters", "征", 40, 43, [ImperialChinaPeriods.Han]),
                SinosphereDynastyNames.CaoWei => new CaoWeiInfo(),
                SinosphereDynastyNames.ShuHan => new ShuHanInfo(),
                SinosphereDynastyNames.EasternWu => new EasternWuInfo(),
                SinosphereDynastyNames.WesternJin => new WesternJinInfo(),
                SinosphereDynastyNames.EasternJin => new EasternJinInfo(),
                SinosphereDynastyNames.FormerLiang => new FormerLiangInfo(),
                SinosphereDynastyNames.LaterLiangOfSixteenKingdoms => new LaterLiangInfo(),
                SinosphereDynastyNames.SouthernLiang => new SouthernLiangInfo(),
                SinosphereDynastyNames.WesternLiang => new WesternLiangInfo(),
                SinosphereDynastyNames.NorthernLiang => new NorthernLiangInfo(),
                SinosphereDynastyNames.FormerYan => new FormerYanInfo(),
                SinosphereDynastyNames.LaterYan => new LaterYanInfo(),
                SinosphereDynastyNames.WesternYan => new SinosphereDynastyInfo("西燕", "Western Yan", "燕", 384, 394, [ImperialChinaPeriods.Jin]),
                SinosphereDynastyNames.SouthernYan => new SouthernYanInfo(),
                SinosphereDynastyNames.NorthernYan => new NorthernYanInfo(),
                SinosphereDynastyNames.FormerQin => new FormerQinInfo(),
                SinosphereDynastyNames.LaterQin => new LaterQinInfo(),
                SinosphereDynastyNames.WesternQin => new WesternQinInfo(),
                SinosphereDynastyNames.FormerZhao => new FormerZhaoInfo(),
                SinosphereDynastyNames.LaterZhao => new LaterZhaoInfo(),
                SinosphereDynastyNames.ChengHan => new ChengHanInfo(),
                SinosphereDynastyNames.HelianXia => new XiaOfSixteenKingdomsInfo(),
                SinosphereDynastyNames.RanWei => new SinosphereDynastyInfo("冉魏", "Ran Wei", "魏", 350, 352, [ImperialChinaPeriods.Jin]),
                SinosphereDynastyNames.Dai => new SinosphereDynastyInfo("代", "Dai", "代", 310, 376, [ImperialChinaPeriods.Jin]),
                SinosphereDynastyNames.LiuSong => new LiuSongInfo(),
                SinosphereDynastyNames.SouthernQi => new SouthernQiInfo(),
                SinosphereDynastyNames.Liang => new LiangInfo(),
                SinosphereDynastyNames.Chen => new ChenInfo(),
                SinosphereDynastyNames.NorthernWei => new NorthernWeiInfo(),
                SinosphereDynastyNames.EasternWei => new EasternWeiInfo(),
                SinosphereDynastyNames.WesternWei => new WesternWeiInfo(),
                SinosphereDynastyNames.NorthernQi => new NorthernQiInfo(),
                SinosphereDynastyNames.NorthernZhou => new NorthernZhouInfo(),
                SinosphereDynastyNames.EarlyLy => new EarlyLyInfo(),
                SinosphereDynastyNames.Sui => new SuiInfo(),
                SinosphereDynastyNames.Tang => new TangInfo(),
                SinosphereDynastyNames.WuZhou => new WuZhouInfo(),
                SinosphereDynastyNames.Tibetan => new SinosphereDynastyInfo("吐蕃", "Tibetan", "吐蕃", 618, 842, [ImperialChinaPeriods.Tang]),
                SinosphereDynastyNames.Balhae => new KoreanDynastyInfo("발해", "渤海", "Balhae", "渤海", 698, 926, [KoreanPeriods.NorthernAndSouthernStates]),
                SinosphereDynastyNames.Nanzhao => new SinosphereDynastyInfo("南诏", "Nanzhao", "南诏", 738, 902, [ImperialChinaPeriods.Tang]),
                SinosphereDynastyNames.LaterBaekje => new KoreanDynastyInfo("후백제", "后百济", "Later Baekje", "백제", 900, 936, [KoreanPeriods.LaterThreeKingdoms]),
                SinosphereDynastyNames.LaterGoguryeo => new KoreanDynastyInfo("후고구려", "后高句丽", "Later Goguryeo", "태봉", 901, 918, [KoreanPeriods.LaterThreeKingdoms]),
                SinosphereDynastyNames.LaterLiang => new LaterLiangOfFiveDynastiesInfo(),
                SinosphereDynastyNames.LaterTang => new LaterTangInfo(),
                SinosphereDynastyNames.LaterJinOfFiveDynasties => new LaterJinOfFiveDynastiesInfo(),
                SinosphereDynastyNames.LaterHan => new LaterHanInfo(),
                SinosphereDynastyNames.LaterZhou => new LaterZhouInfo(),
                SinosphereDynastyNames.YangWu => new WuOfTenKingdomsInfo(),
                SinosphereDynastyNames.SouthernTang => new SouthernTangInfo(),
                SinosphereDynastyNames.FormerShu => new FormerShuInfo(),
                SinosphereDynastyNames.LaterShu => new LaterShuInfo(),
                SinosphereDynastyNames.Wuyue => new WuyueInfo(),
                SinosphereDynastyNames.Min => new MinInfo(),
                SinosphereDynastyNames.Chu => new SouthernChuInfo(),
                SinosphereDynastyNames.SouthernHan => new SouthernHanInfo(),
                SinosphereDynastyNames.Jingnan => new JingnanInfo(),
                SinosphereDynastyNames.NorthernHan => new NorthernHanInfo(),
                SinosphereDynastyNames.NorthernSong => new NorthernSongInfo(),
                SinosphereDynastyNames.SouthernSong => new SouthernSongInfo(),
                SinosphereDynastyNames.Liao => new LiaoInfo(),
                SinosphereDynastyNames.WesternLiao => new WesternLiaoInfo(),
                SinosphereDynastyNames.Goryeo => new KoreanDynastyInfo("고려", "高丽", "Goryeo", "高丽", 918, 1392, [KoreanPeriods.Goryeo]),
                SinosphereDynastyNames.Dali => new SinosphereDynastyInfo("大理", "Dali", "大理", 937, 1253, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms, ImperialChinaPeriods.SongAndContemporaries]),
                SinosphereDynastyNames.Ngo => new VietnameseDynastyInfo("Nhà Ngô", "吴朝", "Ngo", "静海军", 939, 965, [ImperialChinaPeriods.FiveDynastiesAndTenKingdoms, ImperialChinaPeriods.SongAndContemporaries]),
                SinosphereDynastyNames.Dinh => new DinhInfo(),
                SinosphereDynastyNames.EarlyLe => new EarlyLeInfo(),
                SinosphereDynastyNames.Ly => new LyInfo(),
                SinosphereDynastyNames.WesternXia => new WesternXiaInfo(),
                SinosphereDynastyNames.Jin => new JinInfo(),
                SinosphereDynastyNames.Tran => new TranInfo(),
                SinosphereDynastyNames.Yuan => new YuanInfo(),
                SinosphereDynastyNames.GoldenHorde => new MongolUlusInfo("金帐汗国", "钦察汗国", "Golden Horde", "Алтан Орд", "اردوی زرین", "术赤兀鲁思", "Jochi Ulus", "Зүчийн улс", "اُلوسِ جوجی", "Ulūs-i Jūchī", 1242, 1502, [ImperialChinaPeriods.Yuan, ImperialChinaPeriods.Ming]),
                SinosphereDynastyNames.ChagataiKhanate => new MongolUlusInfo("察合台汗国", null, "Chagatai Khanate", "Цагаадайн ханлиг", "خانات جغتای", "察合台兀鲁思", "Chagatai Ulus", "Цагадайн улс", "اُلوسِ جغتای", "Ulūs-i Chaghatāy", 1225, 1347, [ImperialChinaPeriods.Yuan, ImperialChinaPeriods.Ming]),
                SinosphereDynastyNames.Ilkhanate => new MongolUlusInfo("伊利汗国", "旭烈兀汗国", "Ilkhanate", "Ил хаант улс", "ایلخانان", "旭烈兀兀鲁思", "Hülegü Ulus", "Хүлэгүгийн улс", "اُلوسِ هولاکو", "Ulūs-i Hūlākū", 1256, 1335, [ImperialChinaPeriods.Yuan]),
                SinosphereDynastyNames.NorthernYuan => new NorthernYuanInfo(),
                SinosphereDynastyNames.HanSong => new SinosphereDynastyInfo("韩宋", "Han Song", "宋", 1355, 1366, [ImperialChinaPeriods.Yuan]),
                SinosphereDynastyNames.Ming => new MingInfo(),
                SinosphereDynastyNames.Joseon => new KoreanDynastyInfo("조선", "朝鲜", "Joseon", "朝鲜", 1392, 1910, [KoreanPeriods.Joseon, KoreanPeriods.KoreanEmpire, ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing]),
                SinosphereDynastyNames.Ho => new HoInfo(),
                SinosphereDynastyNames.LaterTran => new LaterTranInfo(),
                SinosphereDynastyNames.PrimitiveLe => new PrimitiveLeInfo(),
                SinosphereDynastyNames.Mac => new MacInfo(),
                SinosphereDynastyNames.RestoredLe => new RestoredLeInfo(),
                SinosphereDynastyNames.GreatShun => new SinosphereDynastyInfo("大顺", "Great Shun", "大顺", 1644, 1645, [ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing]),
                SinosphereDynastyNames.GreatXi => new SinosphereDynastyInfo("大西", "Great Xi", "大西", 1644, 1647, [ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing]),
                SinosphereDynastyNames.SouthernMing => new SinosphereDynastyInfo("南明", "Southern Ming", "明", 1644, 1662, [ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing]),
                SinosphereDynastyNames.ZhengMing => new SinosphereDynastyInfo("郑明", "Zheng Ming (Ming-Zheng regime)", "郑氏", 1661, 1683, [ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing]),
                SinosphereDynastyNames.LaterJin => new LaterJinInfo(),
                SinosphereDynastyNames.Qing => new QingInfo(),
                SinosphereDynastyNames.TaipingHeavenlyKingdom => new SinosphereDynastyInfo("太平天国", "Taiping Heavenly Kingdom", "太平天国", 1851, 1864, [ImperialChinaPeriods.Qing]),
                SinosphereDynastyNames.DzungarKhanate => new MongolKhanateInfo("准噶尔汗国", "Dzungar Khanate", "Зүүнгарын хаант улс", "准噶尔汗国", "Зүүнгарын хаант улс", 1634, 1758, [ImperialChinaPeriods.Ming, ImperialChinaPeriods.Qing]),
                SinosphereDynastyNames.TaySon => new TaySonInfo(),
                SinosphereDynastyNames.Nguyen => new NguyenInfo(),
                SinosphereDynastyNames.Hongxian => new HongxianInfo(),
                SinosphereDynastyNames.Manchukuo => new ManchukuoInfo(),
                _ => throw new NotSupportedException($"The dynasty {name} is not supported."),
            };
    }

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternHanReignTitles key) => WesternHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="XinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this XinReignTitles key) => Xin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="XuanhanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this XuanhanReignTitles key) => Xuanhan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternHanReignTitles key) => EasternHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="CaoWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this CaoWeiReignTitles key) => CaoWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="ShuHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this ShuHanReignTitles key) => ShuHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternWuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternWuReignTitles key) => EasternWu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternJinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternJinReignTitles key) => WesternJin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternJinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternJinReignTitles key) => EasternJin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerLiangReignTitles key) => FormerLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterLiangReignTitles key) => LaterLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernLiangReignTitles key) => SouthernLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternLiangReignTitles key) => WesternLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernLiangReignTitles key) => NorthernLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerYanReignTitles key) => FormerYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterYanReignTitles key) => LaterYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernYanReignTitles key) => SouthernYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernYanReignTitles key) => NorthernYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerQinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerQinReignTitles key) => FormerQin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterQinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterQinReignTitles key) => LaterQin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternQinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternQinReignTitles key) => WesternQin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerZhaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerZhaoReignTitles key) => FormerZhao.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterZhaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterZhaoReignTitles key) => LaterZhao.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="ChengHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this ChengHanReignTitles key) => ChengHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="XiaOfSixteenKingdomsReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this XiaOfSixteenKingdomsReignTitles key) => XiaOfSixteenKingdoms.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LiuSongReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LiuSongReignTitles key) => LiuSong.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernQiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernQiReignTitles key) => SouthernQi.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LiangReignTitles key) => Liang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="ChenReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this ChenReignTitles key) => Chen.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernWeiReignTitles key) => NorthernWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternWeiReignTitles key) => EasternWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternWeiReignTitles key) => WesternWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernQiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernQiReignTitles key) => NorthernQi.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernZhouReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernZhouReignTitles key) => NorthernZhou.GetReignTitle(key);

    /// <summary>
    /// Gets the Early Lý reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EarlyLyReignTitles key) => EarlyLy.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SuiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SuiReignTitles key) => Sui.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="TangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this TangReignTitles key) => Tang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterLiangOfFiveDynastiesReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterLiangOfFiveDynastiesReignTitles key) => LaterLiangOfFiveDynasties.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterTangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterTangReignTitles key) => LaterTang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterJinOfFiveDynastiesReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterJinOfFiveDynastiesReignTitles key) => LaterJinOfFiveDynasties.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterHanReignTitles key) => LaterHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterZhouReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterZhouReignTitles key) => LaterZhou.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WuOfTenKingdomsReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WuOfTenKingdomsReignTitles key) => WuOfTenKingdoms.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernTangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernTangReignTitles key) => SouthernTang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerShuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerShuReignTitles key) => FormerShu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterShuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterShuReignTitles key) => LaterShu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WuyueReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WuyueReignTitles key) => Wuyue.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="MinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this MinReignTitles key) => Min.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernChuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernChuReignTitles key) => SouthernChu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernHanReignTitles key) => SouthernHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="JingnanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this JingnanReignTitles key) => Jingnan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernHanReignTitles key) => NorthernHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernSongReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernSongReignTitles key) => NorthernSong.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernSongReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernSongReignTitles key) => SouthernSong.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LiaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LiaoReignTitles key) => Liao.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternLiaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternLiaoReignTitles key) => WesternLiao.GetReignTitle(key);

    /// <summary>
    /// Gets the Đinh reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this DinhReignTitles key) => Dinh.GetReignTitle(key);

    /// <summary>
    /// Gets the Early Lê reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EarlyLeReignTitles key) => EarlyLe.GetReignTitle(key);

    /// <summary>
    /// Gets the Lý reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LyReignTitles key) => Ly.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternXiaReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternXiaReignTitles key) => WesternXia.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="JinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this JinReignTitles key) => Jin.GetReignTitle(key);

    /// <summary>
    /// Gets the Trần reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this TranReignTitles key) => Tran.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="YuanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this YuanReignTitles key) => Yuan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="MingReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this MingReignTitles key)
        => Ming.GetReignTitle(key);

    /// <summary>
    /// Gets the Hồ reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this HoReignTitles key) => Ho.GetReignTitle(key);

    /// <summary>
    /// Gets the Later Trần reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterTranReignTitles key) => LaterTran.GetReignTitle(key);

    /// <summary>
    /// Gets the initial Later Lê reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this PrimitiveLeReignTitles key) => PrimitiveLe.GetReignTitle(key);

    /// <summary>
    /// Gets the Mạc reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this MacReignTitles key) => Mac.GetReignTitle(key);

    /// <summary>
    /// Gets the restored Later Lê reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this RestoredLeReignTitles key) => RestoredLe.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterJinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterJinReignTitles key) => LaterJin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="QingReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this QingReignTitles key)
        => Qing.GetReignTitle(key);

    /// <summary>
    /// Gets the Tây Sơn reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this TaySonReignTitles key) => TaySon.GetReignTitle(key);

    /// <summary>
    /// Gets the Nguyễn reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NguyenReignTitles key) => Nguyen.GetReignTitle(key);
}
