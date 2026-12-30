namespace Violty.Globalization.Tests;

[TestClass]
public sealed class DynastyTests
{
    [TestMethod]
    public void ReignTitleEnumsHaveExpectedCountsAndStartAtOne()
    {
        AssertEraSequence<MingReignTitles>(17);
        AssertEraSequence<TangReignTitles>(75);
        AssertEraSequence<WuZhouReignTitles>(14);
        AssertEraSequence<NorthernSongReignTitles>(35);
        AssertEraSequence<SouthernSongReignTitles>(22);
        AssertEraSequence<LiaoReignTitles>(22);
        AssertEraSequence<WesternLiaoReignTitles>(6);
        AssertEraSequence<WesternXiaReignTitles>(31);
        AssertEraSequence<JinReignTitles>(21);
        AssertEraSequence<DaliReignTitles>(53);
        AssertEraSequence<YuanReignTitles>(16);
        AssertEraSequence<NorthernYuanReignTitles>(3);
        AssertEraSequence<WesternHanReignTitles>(37);
        AssertEraSequence<XinReignTitles>(3);
        AssertEraSequence<XuanhanReignTitles>(1);
        AssertEraSequence<EasternHanReignTitles>(39);
        AssertEraSequence<CaoWeiReignTitles>(10);
        AssertEraSequence<ShuHanReignTitles>(5);
        AssertEraSequence<EasternWuReignTitles>(18);
        AssertEraSequence<WesternJinReignTitles>(16);
        AssertEraSequence<EasternJinReignTitles>(19);
        AssertEraSequence<ChengHanReignTitles>(8);
        AssertEraSequence<FormerZhaoReignTitles>(9);
        AssertEraSequence<LaterZhaoReignTitles>(7);
        AssertEraSequence<FormerLiangReignTitles>(3);
        AssertEraSequence<FormerYanReignTitles>(3);
        AssertEraSequence<FormerQinReignTitles>(8);
        AssertEraSequence<LaterQinReignTitles>(5);
        AssertEraSequence<LaterYanReignTitles>(7);
        AssertEraSequence<WesternQinReignTitles>(6);
        AssertEraSequence<LaterLiangReignTitles>(4);
        AssertEraSequence<SouthernLiangReignTitles>(4);
        AssertEraSequence<NorthernLiangReignTitles>(8);
        AssertEraSequence<WesternLiangReignTitles>(3);
        AssertEraSequence<SouthernYanReignTitles>(3);
        AssertEraSequence<NorthernYanReignTitles>(3);
        AssertEraSequence<XiaOfSixteenKingdomsReignTitles>(6);
        AssertEraSequence<LiuSongReignTitles>(12);
        AssertEraSequence<SouthernQiReignTitles>(8);
        AssertEraSequence<LiangReignTitles>(14);
        AssertEraSequence<ChenReignTitles>(7);
        AssertEraSequence<NorthernWeiReignTitles>(39);
        AssertEraSequence<EasternWeiReignTitles>(4);
        AssertEraSequence<WesternWeiReignTitles>(1);
        AssertEraSequence<NorthernQiReignTitles>(9);
        AssertEraSequence<NorthernZhouReignTitles>(7);
        AssertEraSequence<SuiReignTitles>(4);
        AssertEraSequence<LaterLiangOfFiveDynastiesReignTitles>(5);
        AssertEraSequence<LaterTangReignTitles>(5);
        AssertEraSequence<LaterJinOfFiveDynastiesReignTitles>(2);
        AssertEraSequence<LaterHanReignTitles>(2);
        AssertEraSequence<LaterZhouReignTitles>(2);
        AssertEraSequence<FormerShuReignTitles>(7);
        AssertEraSequence<LaterShuReignTitles>(2);
        AssertEraSequence<WuOfTenKingdomsReignTitles>(6);
        AssertEraSequence<SouthernTangReignTitles>(4);
        AssertEraSequence<WuyueReignTitles>(3);
        AssertEraSequence<MinReignTitles>(5);
        AssertEraSequence<SouthernHanReignTitles>(7);
        AssertEraSequence<NorthernHanReignTitles>(2);
        AssertEraSequence<SouthernChuReignTitles>(1);
        AssertEraSequence<JingnanReignTitles>(1);
        AssertEraSequence<QingReignTitles>(11);
        AssertEraSequence<LaterJinReignTitles>(2);

        Assert.AreEqual(1, (int)MingReignTitles.Hongwu);
        Assert.AreEqual(17, (int)MingReignTitles.Chongzhen);
        Assert.AreEqual(1, (int)TangReignTitles.Wude);
        Assert.AreEqual(75, (int)TangReignTitles.Tianyou);
        Assert.AreEqual(1, (int)NorthernSongReignTitles.Jianlong);
        Assert.AreEqual(35, (int)NorthernSongReignTitles.Jingkang);
        Assert.AreEqual(1, (int)SouthernSongReignTitles.Jianyan);
        Assert.AreEqual(22, (int)SouthernSongReignTitles.Xiangxing);
        Assert.AreEqual(1, (int)LiaoReignTitles.Shence);
        Assert.AreEqual(22, (int)LiaoReignTitles.Baoda);
        Assert.AreEqual(1, (int)WesternLiaoReignTitles.Yanching);
        Assert.AreEqual(6, (int)WesternLiaoReignTitles.Tianxi);
        Assert.AreEqual(1, (int)WesternXiaReignTitles.Xiandao);
        Assert.AreEqual(31, (int)WesternXiaReignTitles.Baoyi);
        Assert.AreEqual(1, (int)JinReignTitles.Shouguo);
        Assert.AreEqual(21, (int)JinReignTitles.Tianxing);
        Assert.AreEqual(1, (int)DaliReignTitles.Wende);
        Assert.AreEqual(53, (int)DaliReignTitles.Tianding);
        Assert.AreEqual(1, (int)YuanReignTitles.Zhongtong);
        Assert.AreEqual(16, (int)YuanReignTitles.Zhizheng);
        Assert.AreEqual(1, (int)NorthernYuanReignTitles.Zhizheng);
        Assert.AreEqual(3, (int)NorthernYuanReignTitles.Tianyuan);
    }

    [TestMethod]
    public void ReignTitlesCalendarUsesDynastyEras()
    {
        var calendar = new ReignTitlesCalendar<MingReignTitles>(Dynasties.Ming);
        var date = calendar.ToDateTime(1, 1, 1, 0, 0, 0, 0, (int)MingReignTitles.Hongwu);
        Assert.AreEqual(new DateTime(1368, 1, 1), date);
        Assert.AreEqual((int)MingReignTitles.Hongwu, calendar.GetEra(date));
        Assert.AreSame(Dynasties.Ming.GetReignTitle(MingReignTitles.Hongwu), calendar.GetReignTitle(date));
        Assert.AreEqual(1, calendar.GetYear(date));
        Assert.AreEqual(29, calendar.GetDaysInMonth(1, 2, (int)MingReignTitles.Hongwu));
        Assert.AreEqual(17, calendar.Eras.Length);
        CollectionAssert.AreEqual(Enum.GetValues<MingReignTitles>().Select(value => (int)value).Reverse().ToArray(), calendar.Eras);
        Assert.AreEqual(new DateTime(1368, 1, 1), calendar.MinSupportedDateTime);
        Assert.AreEqual(new DateTime(1644, 12, 31, 23, 59, 59, 999), calendar.MaxSupportedDateTime);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.ToDateTime(32, 1, 1, 0, 0, 0, 0, (int)MingReignTitles.Hongwu));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.GetEra(new DateTime(1367, 12, 31)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.GetReignTitle(new DateTime(1367, 12, 31)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.GetReignTitle(new DateTime(1645, 1, 1)));
        Assert.AreEqual((int)MingReignTitles.Hongwu, calendar.GetEra(new DateTime(1369, 1, 1)));
        Assert.AreEqual(2, calendar.GetYear(new DateTime(1369, 1, 1)));
    }

    [TestMethod]
    public void ReignTitlesCalendarSelectsLatestOverlappingEra()
    {
        var calendar = new ReignTitlesCalendar<TaySonReignTitles>(Dynasties.TaySon);
        var date = calendar.ToDateTime(2, 1, 1, 0, 0, 0, 0, (int)TaySonReignTitles.QuangTrung);
        Assert.AreEqual(new DateTime(1789, 1, 1), date);
        Assert.AreEqual((int)TaySonReignTitles.QuangTrung, calendar.GetEra(date));
        Assert.AreEqual(2, calendar.GetYear(date));
        Assert.AreEqual((int)TaySonReignTitles.CanhThinh, calendar.GetEra(new DateTime(1793, 12, 31)));

        var easternHan = new ReignTitlesCalendar<EasternHanReignTitles>(Dynasties.EasternHan);
        Assert.AreEqual((int)EasternHanReignTitles.JianwuZhongyuan, easternHan.GetEra(new DateTime(56, 1, 1)));
        Assert.AreEqual(1, easternHan.GetYear(new DateTime(56, 1, 1)));
        Assert.AreEqual((int)EasternHanReignTitles.Yonghan, easternHan.GetEra(new DateTime(189, 12, 31)));
    }

    [TestMethod]
    public void ReignTitlesCalendarSelectsLatestStartBeforeEraValue()
    {
        var calendar = new ReignTitlesCalendar<OverlappingEra>(new OverlappingEraFactory());
        Assert.AreEqual((int)OverlappingEra.Older, calendar.GetEra(new DateTime(1904, 1, 1)));
        Assert.AreEqual(OverlappingEra.Older, calendar.GetReignTitle(new DateTime(1904, 1, 1)).Key);
        Assert.AreEqual((int)OverlappingEra.SameStart, calendar.GetEra(new DateTime(1906, 1, 1)));
        Assert.AreEqual(OverlappingEra.SameStart, calendar.GetReignTitle(new DateTime(1906, 1, 1)).Key);
        Assert.AreEqual(2, calendar.GetYear(new DateTime(1906, 1, 1)));
        Assert.AreEqual((int)OverlappingEra.Older, calendar.GetEra(new DateTime(1909, 1, 1)));
        Assert.AreEqual(OverlappingEra.Older, calendar.GetReignTitle(new DateTime(1909, 1, 1)).Key);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.GetEra(new DateTime(1915, 1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.GetReignTitle(new DateTime(1915, 1, 1)));
    }

    [TestMethod]
    public void ReignTitlesCalendarRejectsInvalidFactoriesAndEras()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new ReignTitlesCalendar<QingReignTitles>(null!));
        var calendar = new ReignTitlesCalendar<QingReignTitles>(Dynasties.Qing);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.GetDaysInMonth(1, 1, 99));
        Assert.AreEqual(new DateTime(1662, 1, 1), calendar.ToDateTime(1, 1, 1, 0, 0, 0, 0, (int)QingReignTitles.Kangxi));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calendar.ToDateTime(62, 1, 1, 0, 0, 0, 0, (int)QingReignTitles.Kangxi));
    }

    [TestMethod]
    public void QingDynastyInfoReturnsChineseNamesAndYears()
    {
        (QingReignTitles Era, string Name, int Start, int End)[] cases =
        [
            (QingReignTitles.Chongde, "崇德", 1636, 1643),
            (QingReignTitles.Shunzhi, "顺治", 1644, 1661),
            (QingReignTitles.Kangxi, "康熙", 1662, 1722),
            (QingReignTitles.Yongzheng, "雍正", 1723, 1735),
            (QingReignTitles.Qianlong, "乾隆", 1736, 1795),
            (QingReignTitles.Jiaqing, "嘉庆", 1796, 1820),
            (QingReignTitles.Daoguang, "道光", 1821, 1850),
            (QingReignTitles.Xianfeng, "咸丰", 1851, 1861),
            (QingReignTitles.Tongzhi, "同治", 1862, 1874),
            (QingReignTitles.Guangxu, "光绪", 1875, 1908),
            (QingReignTitles.Xuantong, "宣统", 1909, 1911),
        ];
        var dynasty = Dynasties.Qing;

        foreach (var (era, name, start, end) in cases)
        {
            var info = dynasty.GetReignTitle(era);
            Assert.AreEqual(name, info.Name, $"Unexpected Chinese name for {era}.");
            Assert.AreEqual(start, info.StartYear, $"Unexpected start year for {era}.");
            Assert.AreEqual(end, info.EndYear, $"Unexpected end year for {era}.");
            Assert.AreSame(info, dynasty.GetReignTitle(era), $"The result for {era} should be cached.");
        }

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => dynasty.GetReignTitle((QingReignTitles)byte.MaxValue));

        var lookupInfo = Dynasties.GetReignTitle(QingReignTitles.Kangxi);
        Assert.AreEqual("康熙", lookupInfo.Name);
        Assert.AreEqual(1662, lookupInfo.StartYear);
        Assert.AreEqual(1722, lookupInfo.EndYear);
    }

    private static void AssertEraSequence<TEnum>(int expectedCount)
        where TEnum : struct, Enum
    {
        var values = Enum.GetValues<TEnum>().Select(value => Convert.ToInt32(value)).ToArray();
        Assert.AreEqual(expectedCount, values.Length);
        CollectionAssert.AreEqual(Enumerable.Range(1, expectedCount).ToArray(), values);
    }

    [TestMethod]
    public void TypedDynastyClassesUseNestedInfoNames()
    {
        Dynasties.WesternHanInfo westernHan = Dynasties.WesternHan;
        Dynasties.QingInfo qing = Dynasties.Qing;
        Dynasties.LaterJinInfo laterJin = Dynasties.LaterJin;
        Assert.AreSame(westernHan, Dynasties.GetDynasty(SinosphereDynastyNames.WesternHan));
        Assert.AreSame(qing, Dynasties.GetDynasty(SinosphereDynastyNames.Qing));
        Assert.AreSame(laterJin, Dynasties.GetDynasty(SinosphereDynastyNames.LaterJin));

        var types = typeof(Dynasties).GetNestedTypes(System.Reflection.BindingFlags.Public)
            .Where(type => !type.IsAbstract && FindDynastyBase(type) is not null)
            .ToArray();
        Assert.AreEqual(63, types.Length);
        var propertyTypes = typeof(Dynasties).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Select(property => property.PropertyType)
            .ToHashSet();
        foreach (var type in types)
        {
            Assert.IsTrue(type.Name.EndsWith("Info", StringComparison.Ordinal), $"Unexpected type name: {type.Name}.");
            Assert.IsFalse(type.Name.EndsWith("DynastyInfo", StringComparison.Ordinal), $"Unexpected type name: {type.Name}.");
            Assert.IsTrue(propertyTypes.Contains(type), $"No typed property exposes {type.Name}.");
        }
    }

    [TestMethod]
    public void TypedDynastyInfoClassesResolveEveryReignTitle()
    {
        var properties = typeof(Dynasties).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        foreach (var property in properties)
        {
            var infoType = property.PropertyType;
            var baseType = infoType;
            while (baseType is not null && (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != typeof(BaseChineseDynastyInfo<>)))
            {
                baseType = baseType.BaseType;
            }

            if (baseType is null) continue;
            var enumType = baseType.GetGenericArguments()[0];
            var get = infoType.GetMethod("GetReignTitle", [enumType]);
            Assert.IsNotNull(get, $"Missing typed Get method on {infoType.Name}.");
            var dynasty = property.GetValue(null);
            Assert.IsNotNull(dynasty);

            foreach (var key in Enum.GetValues(enumType))
            {
                var reignTitle = (ReignTitleInfo)get.Invoke(dynasty, [key])!;
                Assert.IsFalse(string.IsNullOrWhiteSpace(reignTitle.Name), $"Missing title for {infoType.Name}.{key}.");
                Assert.IsTrue(reignTitle.StartYear <= reignTitle.EndYear, $"Invalid dates for {infoType.Name}.{key}.");
                Assert.AreSame(reignTitle, get.Invoke(dynasty, [key]), $"The title for {infoType.Name}.{key} should be cached.");
            }
        }

        Assert.AreNotSame<ReignTitleInfo>(
            Dynasties.Yuan.GetReignTitle(YuanReignTitles.Zhizheng),
            Dynasties.NorthernYuan.GetReignTitle(NorthernYuanReignTitles.Zhizheng));
    }

    [TestMethod]
    public void EveryTypedDynastyListsAllSupportedReignTitles()
    {
        var dynastyTypes = typeof(Dynasties).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.BaseType is not null)
            .Select(type => (Type: type, Base: FindDynastyBase(type)))
            .Where(pair => pair.Base is not null)
            .ToArray();
        Assert.IsTrue(dynastyTypes.Length > 0);

        foreach (var (type, baseType) in dynastyTypes)
        {
            var enumType = baseType!.GetGenericArguments()[0];
            var dynasty = Activator.CreateInstance(type, nonPublic: true);
            Assert.IsNotNull(dynasty, $"Could not create {type.Name}.");
            var list = type.GetMethod(nameof(Dynasties.WesternHan.GetReignTitles));
            var get = type.GetMethod(nameof(Dynasties.WesternHan.GetReignTitle), [enumType]);
            Assert.IsNotNull(list);
            Assert.IsNotNull(get);
            var actual = (System.Collections.IEnumerable?)list.Invoke(dynasty, null);
            Assert.IsNotNull(actual, $"{type.Name} returned no list.");
            var values = actual.Cast<object>().ToArray();
            var expected = Enum.GetValues(enumType).Cast<object>().ToArray();
            CollectionAssert.AreEqual(expected, values, $"Incorrect reign-title values for {type.Name}.");
            foreach (var value in values)
            {
                Assert.IsNotNull(get.Invoke(dynasty, [value]), $"{type.Name} does not support {value}.");
            }
        }
    }

    [TestMethod]
    public void ReignTitleNamesResolveToCachedTypedInformation()
    {
        Assert.AreSame(Dynasties.EasternHan.GetReignTitle(EasternHanReignTitles.Jianwu), Dynasties.EasternHan.GetReignTitle(" 建武 "));
        Assert.AreSame(Dynasties.EasternHan.GetReignTitle(EasternHanReignTitles.Jianwu), Dynasties.EasternHan.GetReignTitle("JIANWU"));
        Assert.AreEqual(TangReignTitles.ShangyuanSuzong, Dynasties.Tang.GetReignTitle("上元").Key);
        Assert.AreEqual(TaySonReignTitles.CanhThinh, Dynasties.TaySon.GetReignTitle(" Cảnh Thịnh ").Key);
        Assert.AreEqual(TaySonReignTitles.CanhThinh, Dynasties.TaySon.GetReignTitle("jing sheng").Key);
        Assert.AreEqual(NguyenReignTitles.BaoDai, Dynasties.Nguyen.GetReignTitle("BẢO ĐẠI").Key);
        Assert.ThrowsExactly<ArgumentNullException>(() => Dynasties.EasternHan.GetReignTitle((string)null!));
        Assert.ThrowsExactly<ArgumentException>(() => Dynasties.TaySon.GetReignTitle("  "));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.EasternHan.GetReignTitle("不存在"));
    }

    [TestMethod]
    public void EveryDynastyResolvesChineseReignTitleNames()
    {
        var factories = typeof(Dynasties).GetNestedTypes()
            .Select(type => (Type: type, Factory: type.GetInterfaces().FirstOrDefault(candidate =>
                candidate.IsGenericType && candidate.GetGenericTypeDefinition() == typeof(IReignTitleFactory<>))))
            .Where(item => !item.Type.IsAbstract && item.Factory is not null)
            .ToArray();
        Assert.IsTrue(factories.Length > 0);
        foreach (var (type, factory) in factories)
        {
            var dynasty = Activator.CreateInstance(type, nonPublic: true);
            Assert.IsNotNull(dynasty);
            var enumType = factory!.GetGenericArguments()[0];
            var getByKey = type.GetMethod(nameof(Dynasties.Qing.GetReignTitle), [enumType]);
            var getByName = type.GetMethod(nameof(Dynasties.Qing.GetReignTitle), [typeof(string)]);
            Assert.IsNotNull(getByKey);
            Assert.IsNotNull(getByName);
            Assert.AreEqual(type, getByName.DeclaringType, $"{type.Name} must override string lookup.");
            var titles = Enum.GetValues(enumType).Cast<object>()
                .Select(key => (Key: key, Info: (ReignTitleInfo)getByKey.Invoke(dynasty, [key])!))
                .ToArray();
            foreach (var (key, info) in titles)
            {
                Assert.AreEqual(key, info.GetType().GetProperty("Key")!.GetValue(info), $"Incorrect key for {type.Name}.{key}.");
                var expected = titles.Last(item => item.Info.Name == info.Name).Info;
                Assert.AreSame(expected, getByName.Invoke(dynasty, [info.Name]), $"Incorrect lookup for {type.Name}.{info.Name}.");
            }
        }
    }

    [TestMethod]
    public void ReignTitleListCanBeOverriddenForASubset()
    {
        BaseChineseDynastyInfo<QingReignTitles> dynasty = new SubsetDynastyInfo();

        CollectionAssert.AreEqual(new[] { QingReignTitles.Kangxi }, dynasty.GetReignTitles().ToArray());
        var info = dynasty.GetReignTitle(QingReignTitles.Kangxi);
        Assert.AreEqual("康熙", info.Name);
        Assert.AreSame(info, dynasty.GetReignTitle(QingReignTitles.Kangxi));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => dynasty.GetReignTitle(QingReignTitles.Shunzhi));
    }

    private sealed class SubsetDynastyInfo : BaseChineseDynastyInfo<QingReignTitles>
    {
        public SubsetDynastyInfo()
            : base("测试", "Test", "测试", 1662, 1722, [])
        {
        }

        public override IReadOnlyList<QingReignTitles> GetReignTitles() => [QingReignTitles.Kangxi];

        protected override ReignTitleInfo<QingReignTitles>? CreateReignTitle(QingReignTitles key) => key switch
        {
            QingReignTitles.Kangxi => new ReignTitleInfo<QingReignTitles>(key, "康熙", 1662, 1722),
            _ => null,
        };
    }

    private static Type? FindDynastyBase(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(BaseChineseDynastyInfo<>)) return current;
        }

        return null;
    }

    [TestMethod]
    public void ReignTitleFactoriesCreateOnDemandAndGetCachesResults()
    {
        var properties = typeof(Dynasties).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        foreach (var property in properties)
        {
            var infoType = property.PropertyType;
            var baseType = infoType;
            while (baseType is not null && (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != typeof(BaseChineseDynastyInfo<>)))
            {
                baseType = baseType.BaseType;
            }

            if (baseType is null) continue;
            var enumType = baseType.GetGenericArguments()[0];
            var dynasty = property.GetValue(null);
            var key = Enum.GetValues(enumType).GetValue(0);
            var create = infoType.GetMethod("CreateReignTitle", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var get = infoType.GetMethod("GetReignTitle", [enumType]);
            Assert.IsNotNull(dynasty);
            Assert.IsNotNull(key);
            Assert.IsNotNull(create);
            Assert.IsNotNull(get);

            var first = create.Invoke(dynasty, [key]);
            var second = create.Invoke(dynasty, [key]);
            Assert.IsNotNull(first, $"Missing title for {infoType.Name}.{key}.");
            Assert.IsNotNull(second);
            Assert.AreNotSame(first, second, $"{infoType.Name}.CreateReignTitle should create the requested title on demand.");
            Assert.AreSame(get.Invoke(dynasty, [key]), get.Invoke(dynasty, [key]), $"{infoType.Name}.GetReignTitle should cache the title.");
        }
    }

    [TestMethod]
    public void RefactoredDynastiesPreserveRepresentativeReignTitleMappings()
    {
        var first = Dynasties.WesternHan.GetReignTitle(WesternHanReignTitles.Jianyuan);
        Assert.AreEqual("建元", first.Name);
        Assert.AreEqual(-140, first.StartYear);
        Assert.AreEqual(-135, first.EndYear);
        var last = Dynasties.WesternHan.GetReignTitle(WesternHanReignTitles.Chushi);
        Assert.AreEqual("初始", last.Name);
        Assert.AreEqual(8, last.StartYear);
        Assert.AreEqual(8, last.EndYear);
        var tang = Dynasties.Tang.GetReignTitle(TangReignTitles.Tianyou);
        Assert.AreEqual("天祐", tang.Name);
        Assert.AreEqual(904, tang.StartYear);
        Assert.AreEqual(907, tang.EndYear);
        var southernSong = Dynasties.SouthernSong.GetReignTitle(SouthernSongReignTitles.Xiangxing);
        Assert.AreEqual("祥兴", southernSong.Name);
        Assert.AreEqual(1278, southernSong.StartYear);
        Assert.AreEqual(1279, southernSong.EndYear);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.WesternHan.GetReignTitle((WesternHanReignTitles)0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.WesternHan.GetReignTitle((WesternHanReignTitles)byte.MaxValue));
    }

    [TestMethod]
    public void NorthernAndSouthernSongUseDistinctReignTitleCatalogs()
    {
        Assert.AreSame(Dynasties.NorthernSong, Dynasties.GetDynasty(SinosphereDynastyNames.NorthernSong));
        Assert.AreSame(Dynasties.SouthernSong, Dynasties.GetDynasty(SinosphereDynastyNames.SouthernSong));
        Assert.AreEqual(35, Dynasties.NorthernSong.GetReignTitles().Count);
        Assert.AreEqual(22, Dynasties.SouthernSong.GetReignTitles().Count);
        Assert.AreSame(Dynasties.NorthernSong.GetReignTitle(NorthernSongReignTitles.Jingkang), Dynasties.GetReignTitle(NorthernSongReignTitles.Jingkang));
        Assert.AreSame(Dynasties.SouthernSong.GetReignTitle(SouthernSongReignTitles.Jianyan), Dynasties.GetReignTitle(SouthernSongReignTitles.Jianyan));
        Assert.AreEqual(1127, Dynasties.NorthernSong.GetReignTitle("靖康").EndYear);
        Assert.AreEqual(1127, Dynasties.SouthernSong.GetReignTitle("jianyan").StartYear);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.NorthernSong.GetReignTitle("建炎"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.SouthernSong.GetReignTitle("靖康"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.NorthernSong.GetReignTitle((NorthernSongReignTitles)36));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.SouthernSong.GetReignTitle((SouthernSongReignTitles)23));

        var north = new ReignTitlesCalendar<NorthernSongReignTitles>(Dynasties.NorthernSong);
        var south = new ReignTitlesCalendar<SouthernSongReignTitles>(Dynasties.SouthernSong);
        Assert.AreEqual(new DateTime(960, 1, 1), north.MinSupportedDateTime);
        Assert.AreEqual(new DateTime(1127, 1, 1), south.MinSupportedDateTime);
        Assert.AreEqual((int)NorthernSongReignTitles.Jingkang, north.GetEra(new DateTime(1127, 1, 1)));
        Assert.AreEqual((int)SouthernSongReignTitles.Jianyan, south.GetEra(new DateTime(1127, 1, 1)));
    }

    [TestMethod]
    public void TypedChineseDynastyKeysMatchFactoryNames()
    {
        Assert.AreEqual(SinosphereDynastyNames.WesternHan, Dynasties.WesternHan.Key);
        Assert.AreEqual(SinosphereDynastyNames.GengshiHan, Dynasties.Xuanhan.Key);
        Assert.AreEqual(SinosphereDynastyNames.LaterLiangOfSixteenKingdoms, Dynasties.LaterLiang.Key);
        Assert.AreEqual(SinosphereDynastyNames.LaterLiang, Dynasties.LaterLiangOfFiveDynasties.Key);
        Assert.AreEqual(SinosphereDynastyNames.LaterJin, Dynasties.LaterJin.Key);
        Assert.AreEqual(SinosphereDynastyNames.Qing, Dynasties.Qing.Key);

        var matchedTypes = new HashSet<Type>();
        foreach (var name in Enum.GetValues<SinosphereDynastyNames>().Distinct())
        {
            var dynasty = name.GetDynasty();
            var concreteType = dynasty.GetType();
            var baseType = concreteType;
            while (baseType != null && (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != typeof(BaseChineseDynastyInfo<>)))
                baseType = baseType.BaseType;
            if (baseType == null) continue;

            var key = concreteType.GetField("Key", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly);
            Assert.IsNotNull(key, $"Missing Key field on {concreteType.Name}.");
            Assert.AreEqual(typeof(SinosphereDynastyNames), key.FieldType);
            Assert.AreEqual(name, key.GetValue(dynasty), $"Incorrect Key on {concreteType.Name}.");
            Assert.IsTrue(matchedTypes.Add(concreteType), $"Multiple factory names for {concreteType.Name}.");
        }

        var declaredTypes = typeof(Dynasties).GetNestedTypes()
            .Where(type => !type.IsAbstract && type.BaseType != null)
            .Where(type =>
            {
                var baseType = type.BaseType;
                while (baseType != null && (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != typeof(BaseChineseDynastyInfo<>)))
                    baseType = baseType.BaseType;
                return baseType != null;
            })
            .ToArray();
        Assert.AreEqual(65, matchedTypes.Count);
        CollectionAssert.AreEquivalent(declaredTypes, matchedTypes.ToArray());
    }

    [TestMethod]
    public void ChineseDynastiesExposeVietnameseAndThaiNames()
    {
        (SinosphereDynastyInfo Dynasty, string Vietnamese, string Thai)[] cases =
        [
            (SinosphereDynastyNames.Xia.GetDynasty(), "Nhà Hạ", "ราชวงศ์เซี่ย"),
            (SinosphereDynastyNames.Shang.GetDynasty(), "Nhà Thương", "ราชวงศ์ซาง"),
            (SinosphereDynastyNames.WesternZhou.GetDynasty(), "Tây Chu", "ราชวงศ์โจวตะวันตก"),
            (SinosphereDynastyNames.EasternZhou.GetDynasty(), "Đông Chu", "ราชวงศ์โจวตะวันออก"),
            (SinosphereDynastyNames.Qin.GetDynasty(), "Nhà Tần", "ราชวงศ์ฉิน"),
            (SinosphereDynastyNames.Tibetan.GetDynasty(), "Thổ Phồn", "จักรวรรดิทิเบต"),
            (SinosphereDynastyNames.Nanzhao.GetDynasty(), "Nam Chiếu", "อาณาจักรน่านเจ้า"),
            (SinosphereDynastyNames.Dali.GetDynasty(), "Đại Lý", "อาณาจักรต้าหลี่"),
            (Dynasties.WesternHan, "Tây Hán", "ราชวงศ์ฮั่นตะวันตก"),
            (Dynasties.Xuanhan, "Huyền Hán", "เสวียนฮั่น"),
            (Dynasties.CaoWei, "Tào Ngụy", "วุยก๊ก"),
            (Dynasties.ShuHan, "Thục Hán", "จ๊กก๊ก"),
            (Dynasties.FormerLiang, "Tiền Lương", "เฉียนเหลียง"),
            (Dynasties.LaterLiang, "Hậu Lương", "โฮ่วเหลียง"),
            (Dynasties.LaterLiangOfFiveDynasties, "Hậu Lương", "ราชวงศ์เหลียงยุคหลัง"),
            (Dynasties.LiuSong, "Lưu Tống", "ราชวงศ์หลิวซ่ง"),
            (Dynasties.Tang, "Nhà Đường", "ราชวงศ์ถัง"),
            (Dynasties.Yuan, "Nhà Nguyên", "ราชวงศ์หยวน"),
            (Dynasties.LaterJin, "Hậu Kim", "ราชวงศ์จินยุคหลัง"),
            (Dynasties.Qing, "Nhà Thanh", "ราชวงศ์ชิง"),
        ];
        var original = System.Globalization.CultureInfo.CurrentUICulture;
        try
        {
            foreach (var (dynasty, vietnamese, thai) in cases)
            {
                foreach (var (culture, expected) in new[]
                {
                    ("vi-VN", vietnamese), ("th-TH", thai),
                    ("zh-CN", dynasty.HistoriographicalDesignationChinese),
                    ("en-US", dynasty.HistoriographicalDesignationEnglish),
                })
                {
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(culture);
                    Assert.AreEqual(expected, dynasty.HistoriographicalDesignation, $"Unexpected {culture} name for {dynasty.HistoriographicalDesignationChinese}.");
                }
            }

            var count = 0;
            foreach (var name in Enum.GetValues<SinosphereDynastyNames>().Distinct())
            {
                var dynasty = name.GetDynasty();
                var type = dynasty.GetType();
                while (type != null && (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(BaseChineseDynastyInfo<>)))
                    type = type.BaseType;
                if (type == null) continue;
                count++;
                foreach (var culture in new[] { "vi-VN", "th-TH" })
                {
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(culture);
                    var actual = dynasty.HistoriographicalDesignation;
                    Assert.IsFalse(string.IsNullOrWhiteSpace(actual), $"Missing {culture} name for {name}.");
                    Assert.AreNotEqual(dynasty.HistoriographicalDesignationChinese, actual, $"Chinese fallback for {name} in {culture}.");
                    Assert.AreNotEqual(dynasty.HistoriographicalDesignationEnglish, actual, $"English fallback for {name} in {culture}.");
                }
            }

            Assert.AreEqual(65, count);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void TypedChineseDynastiesRegisterEveryRequestedLanguage()
    {
        var field = typeof(BaseSinosphereDynastyInfo).GetField("localizedHistoriographicalDesignationMap", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.IsNotNull(field);
        var original = System.Globalization.CultureInfo.CurrentUICulture;
        try
        {
            var count = 0;
            foreach (var name in Enum.GetValues<SinosphereDynastyNames>().Distinct())
            {
                var dynasty = name.GetDynasty();
                var type = dynasty.GetType();
                while (type != null && (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(BaseChineseDynastyInfo<>)))
                    type = type.BaseType;
                if (type == null) continue;
                count++;
                var names = field.GetValue(dynasty) as IDictionary<string, string>;
                Assert.IsNotNull(names, $"Missing name map for {name}.");
                foreach (var (language, culture) in new[]
                {
                    ("ko", "ko-KR"), ("mn", "mn-MN"), ("th", "th-TH"),
                    ("vi", "vi-VN"), ("ja", "ja-JP"), ("ru", "ru-RU"),
                })
                {
                    Assert.IsTrue(names.TryGetValue(language, out var expected), $"Missing {language} name for {name}.");
                    Assert.IsFalse(string.IsNullOrWhiteSpace(expected), $"Empty {language} name for {name}.");
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(culture);
                    Assert.AreEqual(expected, dynasty.HistoriographicalDesignation, $"Unexpected {culture} name for {name}.");
                }
            }

            Assert.AreEqual(65, count);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void EarlyAndRegionalStatesExposeLocalizedHistoriographicalNames()
    {
        (SinosphereDynastyNames Name, string Chinese, string English, string Mongolian, string Russian, string Korean, string Japanese)[] cases =
        [
            (SinosphereDynastyNames.Xia, "夏", "Xia", "Ся улс", "Ся", "하나라", "夏"),
            (SinosphereDynastyNames.Shang, "商", "Shang", "Шан улс", "Шан", "상나라", "商"),
            (SinosphereDynastyNames.WesternZhou, "西周", "Western Zhou", "Баруун Жоу", "Западная Чжоу", "서주", "西周"),
            (SinosphereDynastyNames.EasternZhou, "东周", "Eastern Zhou", "Зүүн Жоу", "Восточная Чжоу", "동주", "東周"),
            (SinosphereDynastyNames.Qin, "秦", "Qin", "Цинь улс", "Цинь", "진나라", "秦"),
            (SinosphereDynastyNames.Tibetan, "吐蕃", "Tibetan", "Төвөдийн эзэнт гүрэн", "Тибетская империя", "토번", "吐蕃"),
            (SinosphereDynastyNames.Nanzhao, "南诏", "Nanzhao", "Наньжао", "Наньчжао", "남조", "南詔"),
            (SinosphereDynastyNames.Dali, "大理", "Dali", "Дали улс", "Дали", "대리국", "大理"),
        ];
        var original = System.Globalization.CultureInfo.CurrentUICulture;
        try
        {
            foreach (var (name, chinese, english, mongolian, russian, korean, japanese) in cases)
            {
                var dynasty = name.GetDynasty();
                foreach (var (culture, expected) in new[]
                {
                    ("mn-MN", mongolian), ("ru-RU", russian), ("ko-KR", korean), ("ja-JP", japanese),
                    ("zh-CN", chinese), ("en-US", english), ("fr-FR", english),
                })
                {
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(culture);
                    Assert.AreEqual(expected, dynasty.HistoriographicalDesignation, $"Unexpected {culture} name for {name}.");
                }
            }
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void SelectedDynastiesExposeLocalizedHistoriographicalNames()
    {
        (SinosphereDynastyInfo Dynasty, string Russian, string Japanese, string Korean, string Mongolian)[] cases =
        [
            (Dynasties.WesternHan, "Западная Хань", "前漢", "전한", "Баруун Хань"),
            (Dynasties.EasternHan, "Восточная Хань", "後漢", "후한", "Зүүн Хань"),
            (Dynasties.CaoWei, "Цао Вэй", "曹魏", "조위", "Цао Вэй"),
            (Dynasties.ShuHan, "Шу Хань", "蜀漢", "촉한", "Шу Хань"),
            (Dynasties.EasternWu, "Восточное У", "東呉", "동오", "Зүүн У"),
            (Dynasties.WesternJin, "Западная Цзинь", "西晋", "서진", "Баруун Жинь"),
            (Dynasties.EasternJin, "Восточная Цзинь", "東晋", "동진", "Зүүн Жинь"),
            (Dynasties.Xin, "Синь", "新", "신나라", "Шинь улс"),
            (Dynasties.Xuanhan, "Сюань Хань", "玄漢", "현한", "Сюань Хань"),
            (Dynasties.FormerLiang, "Ранняя Лян", "前涼", "전량", "Түрүү Лян"),
            (Dynasties.LaterYan, "Поздняя Янь", "後燕", "후연", "Хожуу Янь"),
            (Dynasties.WesternQin, "Западная Цинь", "西秦", "서진", "Баруун Цинь"),
            (Dynasties.HelianXia, "Ся Хэлянь", "胡夏", "호하", "Хэлянь Ся"),
            (Dynasties.LiuSong, "Лю Сун", "劉宋", "유송", "Лю Сүн"),
            (Dynasties.SouthernQi, "Южная Ци", "南斉", "남제", "Өмнөд Ци"),
            (Dynasties.NorthernWei, "Северная Вэй", "北魏", "북위", "Умард Вэй"),
            (Dynasties.WuZhou, "У Чжоу", "武周", "무주", "У Жоу"),
            (Dynasties.LaterLiangOfFiveDynasties, "Поздняя Лян", "後梁", "후량", "Хожуу Лян"),
            (Dynasties.Wuyue, "У Юэ", "呉越", "오월", "Уюэ"),
            (Dynasties.Jingnan, "Цзиннань", "荊南", "형남", "Жиннан"),
            (Dynasties.Sui, "Суй", "隋", "수나라", "Сүй"),
            (Dynasties.Tang, "Тан", "唐", "당나라", "Тан"),
            (Dynasties.WesternLiao, "Западное Ляо", "西遼", "서요", "Баруун Ляо"),
            (Dynasties.NorthernYuan, "Северная Юань", "北元", "북원", "Умард Юань"),
            (Dynasties.NorthernSong, "Северная Сун", "北宋", "북송", "Умард Сүн"),
            (Dynasties.SouthernSong, "Южная Сун", "南宋", "남송", "Өмнөд Сүн"),
            (Dynasties.Liao, "Ляо", "遼", "요나라", "Хятан улс"),
            (Dynasties.WesternXia, "Западная Ся", "西夏", "서하", "Тангуд улс"),
            (Dynasties.Jin, "Цзинь", "金", "금나라", "Алтан улс"),
            (Dynasties.Yuan, "Юань", "元", "원나라", "Их Юань улс"),
            (Dynasties.Ming, "Мин", "明", "명나라", "Мин улс"),
            (Dynasties.LaterJin, "Поздняя Цзинь", "後金", "후금", "Хожуу Алтан улс"),
            (Dynasties.Qing, "Цин", "清", "청나라", "Чин улс"),
            (SinosphereDynastyNames.Hongxian.GetDynasty(), "Империя Хунсянь", "洪憲帝制", "홍헌제제", "Хунсяний эзэнт улс"),
            (SinosphereDynastyNames.Manchukuo.GetDynasty(), "Маньчжоу-го", "満洲国", "만주국", "Манж-го"),
        ];
        var original = System.Globalization.CultureInfo.CurrentUICulture;
        try
        {
            foreach (var (dynasty, russian, japanese, korean, mongolian) in cases)
            {
                foreach (var (culture, expected) in new[] { ("ru-RU", russian), ("ja-JP", japanese), ("ko-KR", korean), ("mn-MN", mongolian), ("en-US", dynasty.HistoriographicalDesignationEnglish), ("zh-CN", dynasty.HistoriographicalDesignationChinese) })
                {
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(culture);
                    Assert.AreEqual(expected, dynasty.HistoriographicalDesignation, $"Unexpected {culture} name for {dynasty.HistoriographicalDesignationChinese}.");
                }
            }
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentUICulture = original;
        }
    }

    [TestMethod]
    public void EveryDistinctEnumValueHasHistoricalInformationAndIsCached()
    {
        var names = Enum.GetValues<SinosphereDynastyNames>().Distinct().ToArray();
        foreach (var name in names)
        {
            var first = Dynasties.GetDynasty(name);
            var second = Dynasties.GetDynasty(name);

            Assert.IsNotNull(first);
            Assert.AreSame(first, second, $"The result for {name} should be cached.");
            Assert.IsFalse(string.IsNullOrWhiteSpace(first.HistoriographicalDesignation));
            Assert.IsFalse(string.IsNullOrWhiteSpace(first.HistoriographicalDesignationEnglish));
            Assert.IsFalse(string.IsNullOrWhiteSpace(first.OfficialName));
            Assert.IsTrue(first.EndYear is null || first.StartYear <= first.EndYear, $"Invalid date range for {name}.");
        }

        Assert.AreSame(Dynasties.WesternHan, Dynasties.GetDynasty(SinosphereDynastyNames.WesternHan));
        Assert.AreSame(Dynasties.Qing, Dynasties.GetDynasty(SinosphereDynastyNames.Qing));
    }

    [TestMethod]
    public void SinosphereDynastyLookupsReturnCachedInstancesConcurrently()
    {
        var names = Enum.GetValues<SinosphereDynastyNames>().Distinct().ToArray();
        var results = new SinosphereDynastyInfo[names.Length * 16];
        Parallel.For(0, results.Length, i => results[i] = names[i % names.Length].GetDynasty());

        for (var i = 0; i < results.Length; i++)
        {
            var name = names[i % names.Length];
            Assert.AreSame(name.GetDynasty(), results[i], $"Unexpected cached instance for {name}.");
            Assert.IsFalse(string.IsNullOrWhiteSpace(results[i].HistoriographicalDesignationEnglish));
        }

        Assert.ThrowsExactly<NotSupportedException>(() => ((SinosphereDynastyNames)0).GetDynasty());
        Assert.ThrowsExactly<NotSupportedException>(() => ((SinosphereDynastyNames)0xFFFF).GetDynasty());
    }

    [TestMethod]
    public void KoreanDynastyConstructorOverloadsPreserveDates()
    {
        var ongoing = new KoreanDynastyInfo("시험", "测试", "Test", "测试", 1, []);
        var ended = new KoreanDynastyInfo("시험", "测试", "Test", "测试", 1, 2, []);

        Assert.IsNull(ongoing.EndYear);
        Assert.AreEqual(2, ended.EndYear);
    }

    [TestMethod]
    public void HistoricalPolityTypeEnumRemainsAvailable()
    {
        Assert.AreEqual(0, (int)ChineseHistoricalPolityType.Unknown);
        Assert.AreEqual(1, (int)ChineseHistoricalPolityType.UnifiedDynasty);
        Assert.AreEqual(2, (int)ChineseHistoricalPolityType.CoexistingPolity);
        Assert.AreEqual(3, (int)ChineseHistoricalPolityType.RegionalPolityUnderUnification);
        Assert.AreEqual(4, (int)ChineseHistoricalPolityType.SemiAutonomousPolity);
        Assert.AreEqual(5, (int)ChineseHistoricalPolityType.ExternalTributaryPolity);
        Assert.AreEqual(6, (int)ChineseHistoricalPolityType.NominallySubjectPolity);
        Assert.AreEqual(7, (int)ChineseHistoricalPolityType.ShortLivedRebelPolity);
        Assert.AreEqual(15, (int)ChineseHistoricalPolityType.Other);
    }

    [TestMethod]
    public void HistoricallySpecifiedEnumValuesRemainStable()
    {
        Assert.AreEqual(0x6200, (int)SinosphereDynastyNames.GengshiHan);
        Assert.AreEqual(0x6300, (int)SinosphereDynastyNames.EasternHan);
        Assert.AreEqual(0x6710, (int)SinosphereDynastyNames.CaoWei);
        Assert.AreEqual(0x6720, (int)SinosphereDynastyNames.ShuHan);
        Assert.AreEqual(0x6730, (int)SinosphereDynastyNames.EasternWu);
        Assert.AreEqual(0xA010, (int)SinosphereDynastyNames.WuZhou);
        Assert.AreEqual(0xA300, (int)SinosphereDynastyNames.Nanzhao);
        Assert.AreEqual(0xA410, (int)SinosphereDynastyNames.LaterBaekje);
        Assert.AreEqual(0xA420, (int)SinosphereDynastyNames.LaterGoguryeo);
        Assert.AreEqual(0xC100, (int)SinosphereDynastyNames.SouthernSong);
        Assert.AreEqual(0xC200, (int)SinosphereDynastyNames.Liao);
        Assert.AreEqual(0xC201, (int)SinosphereDynastyNames.WesternLiao);
        Assert.AreEqual(0xC700, (int)SinosphereDynastyNames.WesternXia);
        Assert.AreEqual(0xC800, (int)SinosphereDynastyNames.Jin);
        Assert.AreEqual(0xC400, (int)SinosphereDynastyNames.Dali);
        Assert.AreEqual(0xEFFF, (int)SinosphereDynastyNames.LaterJin);
        Assert.AreEqual(0xEF03, (int)SinosphereDynastyNames.SouthernMing);
        Assert.AreEqual(0xEF04, (int)SinosphereDynastyNames.ZhengMing);
        Assert.AreEqual(0xE200, (int)SinosphereDynastyNames.NorthernYuan);
        Assert.AreEqual(0xD010, (int)SinosphereDynastyNames.GoldenHorde);
        Assert.AreEqual(0xD020, (int)SinosphereDynastyNames.ChagataiKhanate);
        Assert.AreEqual(0xD030, (int)SinosphereDynastyNames.Ilkhanate);
        Assert.AreEqual(0xF100, (int)SinosphereDynastyNames.DzungarKhanate);
    }

    [TestMethod]
    public void NewlyAddedRegimeValuesAreUnique()
    {
        SinosphereDynastyNames[] addedNames =
        [
            SinosphereDynastyNames.SouthernMing,
            SinosphereDynastyNames.ZhengMing,
            SinosphereDynastyNames.NorthernYuan,
            SinosphereDynastyNames.GoldenHorde,
            SinosphereDynastyNames.ChagataiKhanate,
            SinosphereDynastyNames.Ilkhanate,
            SinosphereDynastyNames.DzungarKhanate,
        ];
        var addedValues = addedNames.Select(name => (int)name).ToArray();
        var existingValues = Enum.GetValues<SinosphereDynastyNames>()
            .Except(addedNames)
            .Select(name => (int)name)
            .ToHashSet();

        Assert.AreEqual(addedValues.Length, addedValues.Distinct().Count());
        Assert.IsFalse(addedValues.Any(existingValues.Contains));
    }

    [TestMethod]
    public void KoreanDynastiesHaveExpectedHistoricalInformation()
    {
        (SinosphereDynastyNames Name, string Chinese, string English, int Start, int End, KoreanDynastiesPeriodInfo Period)[] cases =
        [
            (SinosphereDynastyNames.GijaJoseon, "箕子朝鲜", "Gija Joseon", -1122, -194, Dynasties.KoreanPeriods.EarlyStates),
            (SinosphereDynastyNames.WimanJoseon, "卫满朝鲜", "Wiman Joseon", -194, -108, Dynasties.KoreanPeriods.EarlyStates),
            (SinosphereDynastyNames.Goguryeo, "高句丽", "Goguryeo", -37, 668, Dynasties.KoreanPeriods.ThreeKingdoms),
            (SinosphereDynastyNames.Baekje, "百济", "Baekje", -18, 660, Dynasties.KoreanPeriods.ThreeKingdoms),
            (SinosphereDynastyNames.Silla, "新罗", "Silla", -57, 935, Dynasties.KoreanPeriods.ThreeKingdoms),
            (SinosphereDynastyNames.Gaya, "伽倻", "Gaya Confederacy", 42, 562, Dynasties.KoreanPeriods.ThreeKingdoms),
            (SinosphereDynastyNames.Balhae, "渤海", "Balhae", 698, 926, Dynasties.KoreanPeriods.NorthernAndSouthernStates),
            (SinosphereDynastyNames.LaterBaekje, "后百济", "Later Baekje", 900, 936, Dynasties.KoreanPeriods.LaterThreeKingdoms),
            (SinosphereDynastyNames.LaterGoguryeo, "后高句丽", "Later Goguryeo", 901, 918, Dynasties.KoreanPeriods.LaterThreeKingdoms),
            (SinosphereDynastyNames.Goryeo, "高丽", "Goryeo", 918, 1392, Dynasties.KoreanPeriods.Goryeo),
        ];

        foreach (var (name, chinese, english, start, end, period) in cases)
        {
            var info = Dynasties.GetDynasty(name);
            Assert.AreEqual(chinese, info.HistoriographicalDesignation, $"Unexpected Chinese name for {name}.");
            Assert.AreEqual(english, info.HistoriographicalDesignationEnglish, $"Unexpected English name for {name}.");
            Assert.AreEqual(start, info.StartYear, $"Unexpected start year for {name}.");
            Assert.AreEqual(end, info.EndYear, $"Unexpected end year for {name}.");
            Assert.IsTrue(info.Periods.Contains(period), $"Missing Korean historical period for {name}.");
        }

        var joseon = Dynasties.GetDynasty(SinosphereDynastyNames.Joseon);
        Assert.AreEqual("朝鲜", joseon.HistoriographicalDesignation);
        Assert.AreEqual(1392, joseon.StartYear);
        Assert.AreEqual(1910, joseon.EndYear);
        Assert.IsTrue(joseon.Periods.Contains(Dynasties.KoreanPeriods.KoreanEmpire));
    }

    [TestMethod]
    public void ZhouDynastiesShareTheCombinedHistoricalPeriod()
    {
        var westernZhou = Dynasties.GetDynasty(SinosphereDynastyNames.WesternZhou);
        var easternZhou = Dynasties.GetDynasty(SinosphereDynastyNames.EasternZhou);

        Assert.AreSame(Dynasties.ImperialChinaPeriods.Zhou, westernZhou.Periods.Single());
        Assert.AreSame(Dynasties.ImperialChinaPeriods.Zhou, easternZhou.Periods.Single());
        Assert.AreEqual(-1046, Dynasties.ImperialChinaPeriods.Zhou.StartYear);
        Assert.AreEqual(-221, Dynasties.ImperialChinaPeriods.Zhou.EndYear);
    }

    [TestMethod]
    public void LaterJinStatesAreDistinct()
    {
        var laterJinOfFiveDynasties = Dynasties.GetDynasty(SinosphereDynastyNames.LaterJinOfFiveDynasties);
        var laterJin = Dynasties.GetDynasty(SinosphereDynastyNames.LaterJin);

        Assert.AreEqual(0xB003, (int)SinosphereDynastyNames.LaterJinOfFiveDynasties);
        Assert.AreEqual(0xEFFF, (int)SinosphereDynastyNames.LaterJin);
        Assert.AreEqual("后晋", laterJinOfFiveDynasties.HistoriographicalDesignation);
        Assert.AreEqual("后金", laterJin.HistoriographicalDesignation);
        Assert.AreEqual(936, laterJinOfFiveDynasties.StartYear);
        Assert.AreEqual(947, laterJinOfFiveDynasties.EndYear);
        Assert.AreEqual(1616, laterJin.StartYear);
        Assert.AreEqual(1636, laterJin.EndYear);

        Assert.AreEqual(2, Enum.GetValues<LaterJinReignTitles>().Length);
        var tianming = Dynasties.LaterJin.GetReignTitle(LaterJinReignTitles.Tianming);
        Assert.AreEqual("天命", tianming.Name);
        Assert.AreEqual(1616, tianming.StartYear);
        Assert.AreEqual(1626, tianming.EndYear);
        var tiangcong = Dynasties.GetReignTitle(LaterJinReignTitles.Tiangcong);
        Assert.AreEqual("天聪", tiangcong.Name);
        Assert.AreEqual(1627, tiangcong.StartYear);
        Assert.AreEqual(1636, tiangcong.EndYear);
    }

    [TestMethod]
    public void RebellionAndTransitionStatesHaveExpectedValuesAndInformation()
    {
        (SinosphereDynastyNames Name, int Value, string Chinese, string English, string Official, int Start, int End, SinosphereDynastiesPeriodInfo[] Periods)[] cases =
        [
            (SinosphereDynastyNames.WesternChu, 0x5F02, "西楚", "Western Chu", "楚", -206, -202, [Dynasties.ImperialChinaPeriods.Qin, Dynasties.ImperialChinaPeriods.Han]),
            (SinosphereDynastyNames.ZhangChu, 0x5F01, "张楚", "Zhang Chu", "楚", -209, -208, [Dynasties.ImperialChinaPeriods.Qin]),
            (SinosphereDynastyNames.HanSong, 0xDF01, "韩宋", "Han Song", "宋", 1355, 1366, [Dynasties.ImperialChinaPeriods.Yuan]),
            (SinosphereDynastyNames.SouthernMing, 0xEF03, "南明", "Southern Ming", "明", 1644, 1662, [Dynasties.ImperialChinaPeriods.Ming, Dynasties.ImperialChinaPeriods.Qing]),
            (SinosphereDynastyNames.ZhengMing, 0xEF04, "郑明", "Zheng Ming (Ming-Zheng regime)", "郑氏", 1661, 1683, [Dynasties.ImperialChinaPeriods.Ming, Dynasties.ImperialChinaPeriods.Qing]),
            (SinosphereDynastyNames.NorthernYuan, 0xE200, "北元", "Northern Yuan", "元", 1368, 1635, [Dynasties.ImperialChinaPeriods.Ming, Dynasties.ImperialChinaPeriods.Qing]),
            (SinosphereDynastyNames.GoldenHorde, 0xD010, "钦察汗国", "Golden Horde", "钦察汗国", 1242, 1502, [Dynasties.ImperialChinaPeriods.Yuan, Dynasties.ImperialChinaPeriods.Ming]),
            (SinosphereDynastyNames.ChagataiKhanate, 0xD020, "察合台汗国", "Chagatai Khanate", "察合台汗国", 1225, 1347, [Dynasties.ImperialChinaPeriods.Yuan, Dynasties.ImperialChinaPeriods.Ming]),
            (SinosphereDynastyNames.Ilkhanate, 0xD030, "伊儿汗国", "Ilkhanate", "伊儿汗国", 1256, 1335, [Dynasties.ImperialChinaPeriods.Yuan]),
            (SinosphereDynastyNames.DzungarKhanate, 0xF100, "准噶尔汗国", "Dzungar Khanate", "准噶尔汗国", 1634, 1758, [Dynasties.ImperialChinaPeriods.Ming, Dynasties.ImperialChinaPeriods.Qing]),
            (SinosphereDynastyNames.GreatShun, 0xEF01, "大顺", "Great Shun", "大顺", 1644, 1645, [Dynasties.ImperialChinaPeriods.Ming, Dynasties.ImperialChinaPeriods.Qing]),
            (SinosphereDynastyNames.GreatXi, 0xEF02, "大西", "Great Xi", "大西", 1644, 1647, [Dynasties.ImperialChinaPeriods.Ming, Dynasties.ImperialChinaPeriods.Qing]),
            (SinosphereDynastyNames.TaipingHeavenlyKingdom, 0xF011, "太平天国", "Taiping Heavenly Kingdom", "太平天国", 1851, 1864, [Dynasties.ImperialChinaPeriods.Qing]),
        ];

        foreach (var (name, value, chinese, english, official, start, end, periods) in cases)
        {
            var info = Dynasties.GetDynasty(name);
            Assert.AreEqual(value, (int)name, $"Unexpected value for {name}.");
            Assert.AreEqual(chinese, info.HistoriographicalDesignation, $"Unexpected Chinese name for {name}.");
            Assert.AreEqual(english, info.HistoriographicalDesignationEnglish, $"Unexpected English name for {name}.");
            Assert.AreEqual(official, info.OfficialName, $"Unexpected official name for {name}.");
            Assert.AreEqual(start, info.StartYear, $"Unexpected start year for {name}.");
            Assert.AreEqual(end, info.EndYear, $"Unexpected end year for {name}.");
            CollectionAssert.AreEqual(periods, info.Periods.ToArray(), $"Unexpected periods for {name}.");
            Assert.AreSame(info, Dynasties.GetDynasty(name), $"The result for {name} should be cached.");
        }

        var westernChu = Dynasties.GetDynasty(SinosphereDynastyNames.WesternChu);
        CollectionAssert.AreEqual(new[] { Dynasties.ImperialChinaPeriods.Qin, Dynasties.ImperialChinaPeriods.Han }, westernChu.Periods.ToArray());
    }

    [TestMethod]
    public void ZhouFeudalStateNamesStartAtOneAndAreContiguous()
    {
        var names = Enum.GetValues<ZhouFeudalStateNames>();

        Assert.IsTrue(names.Length > 0);
        Assert.AreEqual(1, (int)names[0]);
        Assert.AreEqual(names.Length, names.Select(name => (int)name).Distinct().Count());

        for (var index = 0; index < names.Length; index++)
        {
            Assert.AreEqual(index + 1, (int)names[index], $"Unexpected value for {names[index]}.");
        }

        Assert.IsTrue(Enum.IsDefined(ZhouFeudalStateNames.Qi));
        Assert.IsTrue(Enum.IsDefined(ZhouFeudalStateNames.Qin));
        Assert.IsTrue(Enum.IsDefined(ZhouFeudalStateNames.Chu));
        Assert.IsTrue(Enum.IsDefined(ZhouFeudalStateNames.TianQi));
        Assert.IsTrue(Enum.IsDefined(ZhouFeudalStateNames.WeiOfThreeJins));

        foreach (var name in names)
        {
            var info = Dynasties.GetFeudalState(name);
            Assert.AreSame(info, Dynasties.GetFeudalState(name), $"The result for {name} should be cached.");
            Assert.IsFalse(string.IsNullOrWhiteSpace(info.OfficialName), $"Missing official name for {name}.");
            Assert.IsTrue(info.OfficialName.Any(character => character is >= '\u4e00' and <= '\u9fff'), $"Official name for {name} should be Chinese.");
            Assert.IsTrue(info.EndYear is null || info.StartYear <= info.EndYear, $"Invalid date range for {name}.");
        }
    }

    [TestMethod]
    public void LookupMethodsRejectUnknownEnumValues()
    {
        Assert.ThrowsExactly<NotSupportedException>(() => Dynasties.GetDynasty((SinosphereDynastyNames)0xFFFF));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Dynasties.GetFeudalState((ZhouFeudalStateNames)0xFFFF));
    }

    private enum OverlappingEra
    {
        Newer = 1,
        SameStart = 2,
        Older = 3,
        Future = 4,
    }

    private sealed class OverlappingEraFactory : IReignTitleFactory<OverlappingEra>
    {
        public ReignTitleInfo<OverlappingEra> GetReignTitle(OverlappingEra key) => key switch
        {
            OverlappingEra.Newer => new(key, "Newer", 1905, 1907),
            OverlappingEra.SameStart => new(key, "SameStart", 1905, 1908),
            OverlappingEra.Older => new(key, "Older", 1900, 1910),
            OverlappingEra.Future => new(key, "Future", 1920, 1921),
            _ => throw new ArgumentOutOfRangeException(nameof(key)),
        };

        public ReignTitleInfo<OverlappingEra> GetReignTitle(string title)
            => GetReignTitle(Enum.Parse<OverlappingEra>(title, ignoreCase: true));
    }
}
