using System.Globalization;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class VietnameseDynastiesTests
{
    [TestMethod]
    public void VietnameseStatesResolveToVietnameseInformation()
    {
        (SinosphereDynastyNames Name, int Start, int End)[] cases =
        [
            (SinosphereDynastyNames.TrungSisters, 40, 43),
            (SinosphereDynastyNames.EarlyLy, 544, 602),
            (SinosphereDynastyNames.Ngo, 939, 965),
            (SinosphereDynastyNames.Dinh, 968, 980),
            (SinosphereDynastyNames.EarlyLe, 980, 1009),
            (SinosphereDynastyNames.Ly, 1009, 1225),
            (SinosphereDynastyNames.Tran, 1225, 1400),
            (SinosphereDynastyNames.Ho, 1400, 1407),
            (SinosphereDynastyNames.LaterTran, 1407, 1413),
            (SinosphereDynastyNames.PrimitiveLe, 1428, 1527),
            (SinosphereDynastyNames.Mac, 1527, 1592),
            (SinosphereDynastyNames.RestoredLe, 1533, 1789),
            (SinosphereDynastyNames.TaySon, 1778, 1802),
            (SinosphereDynastyNames.Nguyen, 1802, 1945),
        ];

        foreach (var (name, start, end) in cases)
        {
            var info = Dynasties.GetDynasty(name);
            Assert.IsInstanceOfType<VietnameseDynastyInfo>(info);
            Assert.AreEqual(start, info.StartYear, $"Unexpected start year for {name}.");
            Assert.AreEqual(end, info.EndYear, $"Unexpected end year for {name}.");
            Assert.AreSame(info, Dynasties.GetDynasty(name));
        }
    }

    [TestMethod]
    public void VietnamesePeriodsHaveExpectedNamesAndDates()
    {
        var periods = Dynasties.VietnamesePeriods;
        Assert.AreSame(periods, Dynasties.VietnamesePeriods);
        (VietnameseDynastiesPeriodInfo Period, string Vietnamese, string Chinese, string English, int Start, int End)[] cases =
        [
            (periods.EarlyStates, "Thời kỳ các quốc gia sơ kỳ", "早期国家时期", "Early States", -1000, -111),
            (periods.NorthernDomination, "Thời kỳ Bắc thuộc", "北属时期", "Northern Domination", -111, 939),
            (periods.Independence, "Thời kỳ độc lập tự chủ", "自主时期", "Independent and Autonomous Period", 939, 1858),
            (periods.FrenchColonial, "Thời kỳ Pháp thuộc", "法国殖民统治时期", "French Colonial Period", 1858, 1945),
        ];

        foreach (var (period, vietnamese, chinese, english, start, end) in cases)
        {
            Assert.AreEqual(vietnamese, period.HistoriographicalDesignationVietnamese);
            Assert.AreEqual(chinese, period.HistoriographicalDesignationChinese);
            Assert.AreEqual(english, period.HistoriographicalDesignationEnglish);
            Assert.AreEqual(start, period.StartYear);
            Assert.AreEqual(end, period.EndYear);
        }
    }

    [TestMethod]
    public void VietnameseNamesFollowUiCulture()
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            var info = Dynasties.EarlyLe;
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("vi-VN");
            Assert.AreEqual("Nhà Tiền Lê", info.HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("zh-CN");
            Assert.AreEqual("前黎朝", info.HistoriographicalDesignation);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            Assert.AreEqual("Early Le", info.HistoriographicalDesignation);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void VerifiedReignTitlesAreAvailableAndCached()
    {
        Verify(Dynasties.EarlyLy, EarlyLyReignTitles.ThienDuc, "天德", 544, 548);
        Verify(Dynasties.Dinh, DinhReignTitles.ThaiBinh, "太平", 970, 980);
        Verify(Dynasties.EarlyLe, EarlyLeReignTitles.CanhThuy, "景瑞", 1008, 1009);
        Verify(Dynasties.Ly, LyReignTitles.CanNinh, "乾宁", 1214, 1216);
        Verify(Dynasties.Ly, LyReignTitles.KienGia, "建嘉", 1211, 1224);
        Verify(Dynasties.Tran, TranReignTitles.DaiDinh, "大定", 1369, 1370);
        Verify(Dynasties.Ho, HoReignTitles.KhaiDai, "开大", 1403, 1407);
        Verify(Dynasties.LaterTran, LaterTranReignTitles.TrungQuang, "重光", 1409, 1413);
        Verify(Dynasties.PrimitiveLe, PrimitiveLeReignTitles.ThaiTrinh, "泰贞", 1504, 1504);
        Verify(Dynasties.Mac, MacReignTitles.QuangBao, "光宝", 1555, 1564);
        Verify(Dynasties.RestoredLe, RestoredLeReignTitles.DucNguyen, "德元", 1674, 1675);
        Verify(Dynasties.TaySon, TaySonReignTitles.ThaiDuc, "泰德", 1778, 1793);
        Verify(Dynasties.TaySon, TaySonReignTitles.QuangTrung, "光中", 1788, 1792);
        Verify(Dynasties.Nguyen, NguyenReignTitles.BaoDai, "保大", 1926, 1945);
        Assert.AreEqual(33, Dynasties.Ly.GetReignTitles().Count());
        Assert.AreEqual(19, Dynasties.Tran.GetReignTitles().Count());
        Assert.AreEqual(14, Dynasties.PrimitiveLe.GetReignTitles().Count());
        Assert.AreEqual(13, Dynasties.Mac.GetReignTitles().Count());
        Assert.AreEqual(29, Dynasties.RestoredLe.GetReignTitles().Count());
        Assert.AreSame(Dynasties.GetReignTitle(EarlyLyReignTitles.ThienDuc), Dynasties.EarlyLy.GetReignTitle(EarlyLyReignTitles.ThienDuc));
        Assert.AreSame(Dynasties.GetReignTitle(DinhReignTitles.ThaiBinh), Dynasties.Dinh.GetReignTitle(DinhReignTitles.ThaiBinh));
        Assert.AreSame(Dynasties.GetReignTitle(EarlyLeReignTitles.CanhThuy), Dynasties.EarlyLe.GetReignTitle(EarlyLeReignTitles.CanhThuy));
        Assert.AreSame(Dynasties.GetReignTitle(LyReignTitles.CanNinh), Dynasties.Ly.GetReignTitle(LyReignTitles.CanNinh));
        Assert.AreSame(Dynasties.GetReignTitle(TranReignTitles.DaiDinh), Dynasties.Tran.GetReignTitle(TranReignTitles.DaiDinh));
        Assert.AreSame(Dynasties.GetReignTitle(HoReignTitles.KhaiDai), Dynasties.Ho.GetReignTitle(HoReignTitles.KhaiDai));
        Assert.AreSame(Dynasties.GetReignTitle(LaterTranReignTitles.TrungQuang), Dynasties.LaterTran.GetReignTitle(LaterTranReignTitles.TrungQuang));
        Assert.AreSame(Dynasties.GetReignTitle(PrimitiveLeReignTitles.ThaiTrinh), Dynasties.PrimitiveLe.GetReignTitle(PrimitiveLeReignTitles.ThaiTrinh));
        Assert.AreSame(Dynasties.GetReignTitle(MacReignTitles.QuangBao), Dynasties.Mac.GetReignTitle(MacReignTitles.QuangBao));
        Assert.AreSame(Dynasties.GetReignTitle(RestoredLeReignTitles.DucNguyen), Dynasties.RestoredLe.GetReignTitle(RestoredLeReignTitles.DucNguyen));
        Assert.AreSame(Dynasties.GetReignTitle(TaySonReignTitles.ThaiDuc), Dynasties.TaySon.GetReignTitle(TaySonReignTitles.ThaiDuc));
        Assert.AreSame(Dynasties.GetReignTitle(NguyenReignTitles.BaoDai), Dynasties.Nguyen.GetReignTitle(NguyenReignTitles.BaoDai));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.Nguyen.GetReignTitle((NguyenReignTitles)0));
    }

    private static void Verify<T>(BaseVietnameseDynastyInfo<T> dynasty, T key, string name, int start, int end)
        where T : struct, Enum
    {
        var title = dynasty.GetReignTitle(key);
        Assert.AreEqual(name, title.Name);
        Assert.AreEqual(start, title.StartYear);
        Assert.AreEqual(end, title.EndYear);
        Assert.AreSame(title, dynasty.GetReignTitle(key));
        CollectionAssert.AreEqual(Enum.GetValues<T>(), dynasty.GetReignTitles().ToArray());
        foreach (var value in dynasty.GetReignTitles()) Assert.IsNotNull(dynasty.GetReignTitle(value));
    }
}
