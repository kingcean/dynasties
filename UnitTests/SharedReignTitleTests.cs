using System.Text.Json;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class SharedReignTitleTests
{
    [TestMethod]
    public void WuZhouHasTheCompleteFormalReignTitleSubset()
    {
        (WuZhouReignTitles Key, string Name, int Start, int End)[] expected =
        [
            (WuZhouReignTitles.Tianshou, "天授", 690, 692),
            (WuZhouReignTitles.Ruyi, "如意", 692, 692),
            (WuZhouReignTitles.Changshou, "长寿", 692, 694),
            (WuZhouReignTitles.Yanzai, "延载", 694, 694),
            (WuZhouReignTitles.Zhengsheng, "证圣", 695, 695),
            (WuZhouReignTitles.TianceWansui, "天册万岁", 695, 696),
            (WuZhouReignTitles.WansuiDengfeng, "万岁登封", 696, 696),
            (WuZhouReignTitles.WansuiTongtian, "万岁通天", 696, 697),
            (WuZhouReignTitles.Shengong, "神功", 697, 697),
            (WuZhouReignTitles.Shengli, "圣历", 698, 700),
            (WuZhouReignTitles.Jiushi, "久视", 700, 701),
            (WuZhouReignTitles.Dazu, "大足", 701, 701),
            (WuZhouReignTitles.ChangAn, "长安", 701, 705),
            (WuZhouReignTitles.Shenlong, "神龙", 705, 707),
        ];

        CollectionAssert.AreEqual(expected.Select(item => item.Key).ToArray(), Dynasties.WuZhou.GetReignTitles().ToArray());
        Assert.AreEqual(75, Dynasties.Tang.GetReignTitles().Count);
        foreach (var (key, name, start, end) in expected)
        {
            var title = Dynasties.WuZhou.GetReignTitle(key);
            Assert.AreEqual(key, title.Key);
            Assert.AreEqual(name, title.Name);
            Assert.AreEqual(start, title.StartYear);
            Assert.AreEqual(end, title.EndYear);
            Assert.AreSame(title, Dynasties.WuZhou.GetReignTitle(name));
            Assert.AreSame(title, Dynasties.WuZhou.GetReignTitle(key.ToString().ToUpperInvariant()));
            Assert.AreSame(title, key.GetReignTitle());
            Assert.IsTrue(Dynasties.WuZhou.TryGetReignTitle(key, out var cached));
            Assert.AreSame(title, cached);

            var tang = Dynasties.Tang.GetReignTitle(name);
            Assert.AreEqual(name, tang.Name);
            Assert.AreEqual(start, tang.StartYear);
            Assert.AreEqual(end, tang.EndYear);
            Assert.AreNotSame<ReignTitleInfo>(title, tang);
        }

        Assert.AreEqual(TangReignTitles.Dazu, Dynasties.Tang.GetReignTitle("DAZU").Key);
        Assert.AreSame(Dynasties.Tang.GetReignTitle("大足"), TangReignTitles.Dazu.GetReignTitle());
        foreach (var name in new[] { "武德", "贞观", "载初", "zaichu", "景龙", "开元", "天祐" })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.WuZhou.GetReignTitle(name));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ((WuZhouReignTitles)0).GetReignTitle());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ((WuZhouReignTitles)255).GetReignTitle());
        Assert.IsFalse(Dynasties.WuZhou.TryGetReignTitle((WuZhouReignTitles)255, out var missing));
        Assert.IsNull(missing);
    }

    [TestMethod]
    public void NorthernYuanHasSeparateErasWithTheOriginalZhizhengEpoch()
    {
        (NorthernYuanReignTitles Key, string Name, int Start, int End)[] expected =
        [
            (NorthernYuanReignTitles.Zhizheng, "至正", 1341, 1370),
            (NorthernYuanReignTitles.Xuanguang, "宣光", 1371, 1378),
            (NorthernYuanReignTitles.Tianyuan, "天元", 1379, 1388),
        ];

        CollectionAssert.AreEqual(expected.Select(item => item.Key).ToArray(), Dynasties.NorthernYuan.GetReignTitles().ToArray());
        Assert.AreEqual(16, Dynasties.Yuan.GetReignTitles().Count);
        foreach (var (key, name, start, end) in expected)
        {
            var title = Dynasties.NorthernYuan.GetReignTitle(key);
            Assert.AreEqual(key, title.Key);
            Assert.AreEqual(name, title.Name);
            Assert.AreEqual(start, title.StartYear);
            Assert.AreEqual(end, title.EndYear);
            Assert.AreSame(title, Dynasties.NorthernYuan.GetReignTitle(name));
            Assert.AreSame(title, Dynasties.NorthernYuan.GetReignTitle(key.ToString().ToUpperInvariant()));
            Assert.AreSame(title, key.GetReignTitle());
            Assert.IsTrue(Dynasties.NorthernYuan.TryGetReignTitle(key, out var cached));
            Assert.AreSame(title, cached);
        }

        var yuan = Dynasties.Yuan.GetReignTitle(YuanReignTitles.Zhizheng);
        var northernYuan = Dynasties.NorthernYuan.GetReignTitle(NorthernYuanReignTitles.Zhizheng);
        Assert.AreEqual(1341, yuan.StartYear);
        Assert.AreEqual(1370, yuan.EndYear);
        Assert.AreEqual(yuan.StartYear, northernYuan.StartYear);
        Assert.AreEqual(yuan.EndYear, northernYuan.EndYear);
        Assert.AreNotSame<ReignTitleInfo>(yuan, northernYuan);
        foreach (var name in new[] { "宣光", "xuanguang", "天元", "tianyuan" })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.Yuan.GetReignTitle(name));
        foreach (var name in new[] { "中统", "zhongtong", "至元", "zhiyuan" })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.NorthernYuan.GetReignTitle(name));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.Yuan.GetReignTitle((YuanReignTitles)17));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.Yuan.GetReignTitle((YuanReignTitles)18));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ((NorthernYuanReignTitles)0).GetReignTitle());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ((NorthernYuanReignTitles)255).GetReignTitle());
        Assert.IsFalse(Dynasties.NorthernYuan.TryGetReignTitle((NorthernYuanReignTitles)255, out var missing));
        Assert.IsNull(missing);
    }

    [TestMethod]
    public void SplitCatalogJsonContainsOnlyTheSupportedErasAndPreservesDates()
    {
        using var tang = JsonDocument.Parse(Dynasties.Tang.ToJson().ToString());
        using var wuZhou = JsonDocument.Parse(Dynasties.WuZhou.ToJson().ToString());
        using var yuan = JsonDocument.Parse(Dynasties.Yuan.ToJson().ToString());
        using var northernYuan = JsonDocument.Parse(Dynasties.NorthernYuan.ToJson().ToString());
        var tangTitles = tang.RootElement.GetProperty("reignTitles");
        var wuTitles = wuZhou.RootElement.GetProperty("reignTitles");
        var yuanTitles = yuan.RootElement.GetProperty("reignTitles");
        var northTitles = northernYuan.RootElement.GetProperty("reignTitles");
        Assert.AreEqual(75, tangTitles.GetArrayLength());
        Assert.AreEqual(14, wuTitles.GetArrayLength());
        Assert.AreEqual(16, yuanTitles.GetArrayLength());
        Assert.AreEqual(3, northTitles.GetArrayLength());
        CollectionAssert.AreEqual(
            new[] { "天授", "如意", "长寿", "延载", "证圣", "天册万岁", "万岁登封", "万岁通天", "神功", "圣历", "久视", "大足", "长安", "神龙" },
            wuTitles.EnumerateArray().Select(item => item.GetProperty("title").GetString()).ToArray());
        CollectionAssert.AreEqual(
            new[] { "至正", "宣光", "天元" },
            northTitles.EnumerateArray().Select(item => item.GetProperty("title").GetString()).ToArray());
        Assert.IsFalse(yuanTitles.EnumerateArray().Any(item => item.GetProperty("title").GetString() is "宣光" or "天元"));
        foreach (var titles in new[] { tangTitles, wuTitles })
        {
            var dazu = titles.EnumerateArray().Single(item => item.GetProperty("title").GetString() == "大足");
            Assert.AreEqual(701, dazu.GetProperty("startYear").GetInt32());
            Assert.AreEqual(701, dazu.GetProperty("endYear").GetInt32());
            var shenlong = titles.EnumerateArray().Single(item => item.GetProperty("title").GetString() == "神龙");
            Assert.AreEqual(705, shenlong.GetProperty("startYear").GetInt32());
            Assert.AreEqual(707, shenlong.GetProperty("endYear").GetInt32());
        }

        foreach (var titles in new[] { yuanTitles, northTitles })
        {
            var zhizheng = titles.EnumerateArray().Single(item => item.GetProperty("title").GetString() == "至正");
            Assert.AreEqual(1341, zhizheng.GetProperty("startYear").GetInt32());
            Assert.AreEqual(1370, zhizheng.GetProperty("endYear").GetInt32());
        }

        Assert.AreEqual(Dynasties.Yuan.OfficialNameEnglish, yuan.RootElement.GetProperty("officialName#en").GetString());
        Assert.AreEqual(Dynasties.Yuan.OfficialNameMongolianCyrillic, yuan.RootElement.GetProperty("officialName#mn").GetString());
        Assert.AreEqual(Dynasties.Yuan.HistoriographicalDesignationPersian, yuan.RootElement.GetProperty("title#fa").GetString());
    }

    [TestMethod]
    public void SplitCalendarsRetainFullEraEpochsAndChronologicalTieBreaking()
    {
        var tang = new ReignTitlesCalendar<TangReignTitles>(Dynasties.Tang);
        var wuZhou = new ReignTitlesCalendar<WuZhouReignTitles>(Dynasties.WuZhou);
        Assert.AreEqual((int)TangReignTitles.ChangAn, tang.GetEra(new DateTime(701, 1, 1)));
        Assert.AreEqual((int)WuZhouReignTitles.ChangAn, wuZhou.GetEra(new DateTime(701, 1, 1)));
        Assert.AreEqual(new DateTime(701, 1, 1), tang.ToDateTime(1, 1, 1, 0, 0, 0, 0, (int)TangReignTitles.Dazu));
        Assert.AreEqual(new DateTime(701, 1, 1), wuZhou.ToDateTime(1, 1, 1, 0, 0, 0, 0, (int)WuZhouReignTitles.Dazu));
        Assert.AreEqual(new DateTime(690, 1, 1), wuZhou.MinSupportedDateTime);
        Assert.AreEqual(new DateTime(707, 12, 31, 23, 59, 59, 999), wuZhou.MaxSupportedDateTime);
        Assert.AreEqual(3, wuZhou.GetYear(new DateTime(707, 1, 1)));
        Assert.AreEqual(new DateTime(707, 1, 1), wuZhou.ToDateTime(3, 1, 1, 0, 0, 0, 0, (int)WuZhouReignTitles.Shenlong));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => wuZhou.GetEra(new DateTime(689, 12, 31)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => wuZhou.GetEra(new DateTime(708, 1, 1)));

        var yuan = new ReignTitlesCalendar<YuanReignTitles>(Dynasties.Yuan);
        var northernYuan = new ReignTitlesCalendar<NorthernYuanReignTitles>(Dynasties.NorthernYuan);
        Assert.AreEqual(new DateTime(1341, 1, 1), northernYuan.MinSupportedDateTime);
        Assert.AreEqual(new DateTime(1388, 12, 31, 23, 59, 59, 999), northernYuan.MaxSupportedDateTime);
        Assert.AreEqual(28, yuan.GetYear(new DateTime(1368, 1, 1)));
        Assert.AreEqual(28, northernYuan.GetYear(new DateTime(1368, 1, 1)));
        Assert.AreEqual(30, northernYuan.GetYear(new DateTime(1370, 1, 1)));
        Assert.AreEqual((int)NorthernYuanReignTitles.Xuanguang, northernYuan.GetEra(new DateTime(1371, 1, 1)));
        Assert.AreEqual(1, northernYuan.GetYear(new DateTime(1371, 1, 1)));
        Assert.AreEqual(new DateTime(1368, 1, 1), northernYuan.ToDateTime(28, 1, 1, 0, 0, 0, 0, (int)NorthernYuanReignTitles.Zhizheng));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => yuan.GetEra(new DateTime(1371, 1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => northernYuan.GetEra(new DateTime(1340, 12, 31)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => northernYuan.GetEra(new DateTime(1389, 1, 1)));
    }
}
