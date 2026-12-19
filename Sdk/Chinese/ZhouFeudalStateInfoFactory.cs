using System;
using System.Collections.Generic;
using System.Text;

namespace Violty.Globalization;

public static partial class Dynasties
{
    private static readonly Lock zhouFeudalStatesLock = new();
    private static readonly Dictionary<ZhouFeudalStateNames, ZhouFeudalStateInfo> zhouFeudalStatesCache = [];

    /// <summary>
    /// Gets the historical information for the specified Zhou-era feudal state.
    /// </summary>
    /// <param name="name">The feudal state to look up.</param>
    /// <returns>The historiographical name, Chinese official name, dates, and Zhou phases.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="name"/> is not a supported state.</exception>
    public static ZhouFeudalStateInfo GetFeudalState(ZhouFeudalStateNames name)
    {
        if (zhouFeudalStatesCache.TryGetValue(name, out var cached)) return cached;
        lock (zhouFeudalStatesLock)
        {
            if (zhouFeudalStatesCache.TryGetValue(name, out cached)) return cached;
            cached = name switch
            {
                ZhouFeudalStateNames.Qi => new ZhouFeudalStateInfo("齐国", "Qi", "齐", -1046, -386, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.TianQi => new ZhouFeudalStateInfo("田齐", "Tian Qi", "田齐", -386, -221, [ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Lu => new ZhouFeudalStateInfo("鲁国", "Lu", "鲁", -1046, -256, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Jin => new ZhouFeudalStateInfo("晋国", "Jin", "晋", -1033, -349, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Qin => new ZhouFeudalStateInfo("秦国", "Qin", "秦", -900, -221, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Chu => new ZhouFeudalStateInfo("楚国", "Chu", "楚", -1046, -223, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Song => new ZhouFeudalStateInfo("宋国", "Song", "宋", -1040, -286, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Wei => new ZhouFeudalStateInfo("卫国", "Wei", "卫", -1040, -209, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Zheng => new ZhouFeudalStateInfo("郑国", "Zheng", "郑", -806, -375, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Yan => new ZhouFeudalStateInfo("燕国", "Yan", "燕", -1046, -222, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Chen => new ZhouFeudalStateInfo("陈国", "Chen", "陈", -1046, -478, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Cai => new ZhouFeudalStateInfo("蔡国", "Cai", "蔡", -1046, -447, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Cao => new ZhouFeudalStateInfo("曹国", "Cao", "曹", -1041, -487, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Wu => new ZhouFeudalStateInfo("吴国", "Wu", "吴", -1096, -473, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Yue => new ZhouFeudalStateInfo("越国", "Yue", "越", -1046, -222, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Teng => new ZhouFeudalStateInfo("滕国", "Teng", "滕", -1046, -297, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Xue => new ZhouFeudalStateInfo("薛国", "Xue", "薛", -1046, -298, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Zhu => new ZhouFeudalStateInfo("邾国", "Zhu", "邾", -1046, -255, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Ju => new ZhouFeudalStateInfo("莒国", "Ju", "莒", -1046, -431, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Han => new ZhouFeudalStateInfo("韩国", "Han", "韩", -403, -230, [ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Zhao => new ZhouFeudalStateInfo("赵国", "Zhao", "赵", -403, -222, [ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.WeiOfThreeJins => new ZhouFeudalStateInfo("魏国", "Wei", "魏", -403, -225, [ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Zhongshan => new ZhouFeudalStateInfo("中山国", "Zhongshan", "中山", -414, -296, [ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Xu => new ZhouFeudalStateInfo("徐国", "Xu", "徐", -1046, -512, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.XuOfJiang => new ZhouFeudalStateInfo("许国", "Xu", "许", -806, -576, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.QiOfYu => new ZhouFeudalStateInfo("杞国", "Qi", "杞", -1046, -445, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Ji => new ZhouFeudalStateInfo("纪国", "Ji", "纪", -1046, -690, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Tan => new ZhouFeudalStateInfo("谭国", "Tan", "谭", -1046, -684, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Lai => new ZhouFeudalStateInfo("莱国", "Lai", "莱", -1046, -567, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Zhuqi => new ZhouFeudalStateInfo("祝其国", "Zhuqi", "祝其", -1046, -500, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Xuju => new ZhouFeudalStateInfo("须句国", "Xuju", "须句", -1046, -639, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Ren => new ZhouFeudalStateInfo("任国", "Ren", "任", -1046, -500, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.TanOfTan => new ZhouFeudalStateInfo("郯国", "Tan", "郯", -1046, -414, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Fei => new ZhouFeudalStateInfo("费国", "Fei", "费", -1046, -568, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Zeng => new ZhouFeudalStateInfo("鄫国", "Zeng", "鄫", -1046, -567, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Pi => new ZhouFeudalStateInfo("邳国", "Pi", "邳", -1046, -512, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Shen => new ZhouFeudalStateInfo("申国", "Shen", "申", -1046, -688, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.ShenOfShen => new ZhouFeudalStateInfo("沈国", "Shen", "沈", -1046, -506, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Xi => new ZhouFeudalStateInfo("息国", "Xi", "息", -1046, -680, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Huang => new ZhouFeudalStateInfo("黄国", "Huang", "黄", -1046, -648, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Deng => new ZhouFeudalStateInfo("邓国", "Deng", "邓", -1046, -678, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Jiang => new ZhouFeudalStateInfo("江国", "Jiang", "江", -1046, -623, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Ying => new ZhouFeudalStateInfo("应国", "Ying", "应", -1046, -512, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.E => new ZhouFeudalStateInfo("鄂国", "E", "鄂", -1046, -863, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Sui => new ZhouFeudalStateInfo("随国", "Sui", "随", -1046, -706, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Tang => new ZhouFeudalStateInfo("唐国", "Tang", "唐", -1046, -505, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Yun => new ZhouFeudalStateInfo("郧国", "Yun", "郧", -1046, -611, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Jiao => new ZhouFeudalStateInfo("绞国", "Jiao", "绞", -1046, -700, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.JiaoOfGu => new ZhouFeudalStateInfo("焦国", "Jiao", "焦", -1046, -777, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Luo => new ZhouFeudalStateInfo("罗国", "Luo", "罗", -1046, -690, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Ruo => new ZhouFeudalStateInfo("鄀国", "Ruo", "鄀", -1046, -635, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Quan => new ZhouFeudalStateInfo("权国", "Quan", "权", -1046, -704, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.LaiOfChu => new ZhouFeudalStateInfo("赖国", "Lai", "赖", -1046, -538, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Yong => new ZhouFeudalStateInfo("庸国", "Yong", "庸", -1046, -611, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.JuOfChu => new ZhouFeudalStateInfo("举国", "Ju", "举", -1046, -473, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Gu => new ZhouFeudalStateInfo("谷国", "Gu", "谷", -1046, -640, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Xiang => new ZhouFeudalStateInfo("向国", "Xiang", "向", -1046, -721, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Xian => new ZhouFeudalStateInfo("弦国", "Xian", "弦", -1046, -655, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Dao => new ZhouFeudalStateInfo("道国", "Dao", "道", -1046, -640, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Dun => new ZhouFeudalStateInfo("顿国", "Dun", "顿", -1046, -496, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Hu => new ZhouFeudalStateInfo("胡国", "Hu", "胡", -1046, -495, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.WesternGuo => new ZhouFeudalStateInfo("西虢国", "Western Guo", "虢", -1046, -687, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.EasternGuo => new ZhouFeudalStateInfo("东虢国", "Eastern Guo", "虢", -1046, -767, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Yu => new ZhouFeudalStateInfo("虞国", "Yu", "虞", -1046, -655, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Rui => new ZhouFeudalStateInfo("芮国", "Rui", "芮", -1046, -640, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Huo => new ZhouFeudalStateInfo("霍国", "Huo", "霍", -1046, -661, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Guan => new ZhouFeudalStateInfo("管国", "Guan", "管", -1046, -1039, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Gong => new ZhouFeudalStateInfo("共国", "Gong", "共", -1046, -841, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Mao => new ZhouFeudalStateInfo("毛国", "Mao", "毛", -1046, -700, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Fan => new ZhouFeudalStateInfo("樊国", "Fan", "樊", -1046, -635, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Dan => new ZhouFeudalStateInfo("单国", "Dan", "单", -1046, -500, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Feng => new ZhouFeudalStateInfo("酆国", "Feng", "酆", -1046, -1023, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Yin => new ZhouFeudalStateInfo("殷国", "Yin", "殷", -1046, -771, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Xing => new ZhouFeudalStateInfo("邢国", "Xing", "邢", -1040, -635, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Shao => new ZhouFeudalStateInfo("召国", "Shao", "召", -1046, -771, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Bi => new ZhouFeudalStateInfo("毕国", "Bi", "毕", -1046, -800, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Xie => new ZhouFeudalStateInfo("谢国", "Xie", "谢", -1046, -688, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.WeiOfWei => new ZhouFeudalStateInfo("韦国", "Wei", "韦", -1046, -660, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Li => new ZhouFeudalStateInfo("黎国", "Li", "黎", -1046, -594, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Geng => new ZhouFeudalStateInfo("耿国", "Geng", "耿", -1046, -661, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Jia => new ZhouFeudalStateInfo("贾国", "Jia", "贾", -1046, -678, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Huan => new ZhouFeudalStateInfo("桓国", "Huan", "桓", -1046, -705, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Dai => new ZhouFeudalStateInfo("戴国", "Dai", "戴", -1046, -475, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Hui => new ZhouFeudalStateInfo("鄶国", "Hui", "鄶", -1046, -769, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.Ruan => new ZhouFeudalStateInfo("阮国", "Ruan", "阮", -1046, -654, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Liu => new ZhouFeudalStateInfo("刘国", "Liu", "刘", -1046, -771, [ZhouPeriod.WesternZhou]),
                ZhouFeudalStateNames.XiangOfChu => new ZhouFeudalStateInfo("项国", "Xiang", "项", -1046, -704, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Zhongwu => new ZhouFeudalStateInfo("钟吾国", "Zhongwu", "钟吾", -1046, -512, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.HanOfHan => new ZhouFeudalStateInfo("邗国", "Han", "邗", -1046, -486, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Peng => new ZhouFeudalStateInfo("彭国", "Peng", "彭", -1046, -648, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.YanOfYan => new ZhouFeudalStateInfo("偃国", "Yan", "偃", -1046, -512, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Shu => new ZhouFeudalStateInfo("舒国", "Shu", "舒", -1046, -548, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Liao => new ZhouFeudalStateInfo("蓼国", "Liao", "蓼", -1046, -622, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Mi => new ZhouFeudalStateInfo("密国", "Mi", "密", -1046, -687, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Yiqu => new ZhouFeudalStateInfo("义渠国", "Yiqu", "义渠", -770, -272, [ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Ba => new ZhouFeudalStateInfo("巴国", "Ba", "巴", -1046, -316, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.ShuOfShu => new ZhouFeudalStateInfo("蜀国", "Shu", "蜀", -1046, -316, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.JuOfShu => new ZhouFeudalStateInfo("苴国", "Ju", "苴", -1046, -316, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn, ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.Guzhu => new ZhouFeudalStateInfo("孤竹国", "Guzhu", "孤竹", -1046, -664, [ZhouPeriod.WesternZhou, ZhouPeriod.SpringAndAutumn]),
                ZhouFeudalStateNames.Anling => new ZhouFeudalStateInfo("安陵国", "Anling", "安陵", -278, -225, [ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.EasternZhouState => new ZhouFeudalStateInfo("东周国", "Eastern Zhou State", "东周", -367, -249, [ZhouPeriod.WarringStates]),
                ZhouFeudalStateNames.WesternZhouState => new ZhouFeudalStateInfo("西周国", "Western Zhou State", "西周", -440, -256, [ZhouPeriod.WarringStates]),
                _ => throw new ArgumentOutOfRangeException(nameof(name), name.ToString(), null),
            };

            zhouFeudalStatesCache.Add(name, cached);
            return cached;
        }
    }
}
