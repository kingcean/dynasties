using System;
using System.Collections.Generic;
using System.Text;

namespace Violty.Globalization;

/// <summary>
/// Provides historical periods associated with Chinese dynasties.
/// </summary>
public class ImperialChinaDynastiesPeriodCollection
{
    /// <summary>
    /// Gets the Five Emperors period (五帝; c. 2698–2205 BCE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo FiveEmperors { get; } = new("五帝", "Five Emperors", -2698, -2205);

    /// <summary>
    /// Gets the Xia period (夏; c. 2070–1600 BCE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Xia { get; } = new("夏", "Xia", -2070, -1600);

    /// <summary>
    /// Gets the Shang period (商; c. 1600–1046 BCE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Shang { get; } = new("商", "Shang", -1600, -1046);

    /// <summary>
    /// Gets the combined Zhou period (周; Western Zhou, Spring and Autumn, and Warring States; 1046–221 BCE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Zhou { get; } = new("周", "Zhou", -1046, -221);

    /// <summary>
    /// Gets the Qin period (秦; 221–206 BCE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Qin { get; } = new("秦", "Qin", -221, -206);

    /// <summary>
    /// Gets the Han period (汉; 202 BCE–220 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Han { get; } = new("汉", "Han", -202, 220);

    /// <summary>
    /// Gets the Three Kingdoms period (三国; 220–280 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo ThreeKingdoms { get; } = new("三国", "Three Kingdoms", 220, 280);

    /// <summary>
    /// Gets the Jin and Sixteen Kingdoms period (晋与十六国; 265–439 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Jin { get; } = new("晋与十六国", "Jin and Sixteen Kingdoms", 265, 439);

    /// <summary>
    /// Gets the Northern and Southern Dynasties period (南北朝; 420–589 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo NorthernAndSouthern { get; } = new("南北朝", "Northern and Southern Dynasties", 420, 589);

    /// <summary>
    /// Gets the Sui period (隋; 581–618 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Sui { get; } = new("隋", "Sui", 581, 618);

    /// <summary>
    /// Gets the Tang period (唐; 618–907 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Tang { get; } = new("唐", "Tang", 618, 907);

    /// <summary>
    /// Gets the Five Dynasties and Ten Kingdoms period (五代十国; 907–979 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo FiveDynastiesAndTenKingdoms { get; } = new("五代十国", "Five Dynasties and Ten Kingdoms", 907, 979);

    /// <summary>
    /// Gets the Song and its contemporaries period (辽宋夏金; 960–1279 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo SongAndContemporaries { get; } = new("辽宋夏金", "The Song and Its Contemporaries", 960, 1279);

    /// <summary>
    /// Gets the Yuan period (元; 1271–1368 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Yuan { get; } = new("元", "Yuan", 1271, 1368);

    /// <summary>
    /// Gets the Ming period (明; 1368–1644 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Ming { get; } = new("明", "Ming", 1368, 1644);

    /// <summary>
    /// Gets the Qing period (清; 1644–1912 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Qing { get; } = new("清", "Qing", 1644, 1912);
}

/// <summary>
/// Provides periods associated with post imperial China, including modern and contemporary.
/// </summary>
public class PostImperialChinaPeriodCollection
{
    /// <summary>
    /// Gets the Republican period (民国; 1912–1949 CE).
    /// </summary>
    public SinosphereDynastiesPeriodInfo Republican { get; } = new("民国", "Republic", 1912, 1949);

    /// <summary>
    /// Gets the PRC period (新中国; 中华人民共和国; 1949 CE - present).
    /// </summary>
    public SinosphereDynastiesPeriodInfo PRC { get; } = new("新中国", "PRC", 1949, 9999);
}

/// <summary>
/// Provides historical periods associated with Korean dynasties.
/// </summary>
public class KoreanDynastiesPeriodCollection
{
    /// <summary>
    /// Gets the Early States period (早期国家时期; c. 1122–57 BCE).
    /// </summary>
    public KoreanDynastiesPeriodInfo EarlyStates { get; } = new("초기 국가", "早期国家时期", "Early States", -1122, -57);

    /// <summary>
    /// Gets the Three Kingdoms period (三国时期; 57 BCE–668 CE).
    /// </summary>
    public KoreanDynastiesPeriodInfo ThreeKingdoms { get; } = new("삼국", "三国时期", "Three Kingdoms", -57, 668);

    /// <summary>
    /// Gets the Northern and Southern States period (南北国时期; 698–935 CE).
    /// </summary>
    public KoreanDynastiesPeriodInfo NorthernAndSouthernStates { get; } = new("남북국", "南北国时期", "Northern and Southern States", 698, 935);

    /// <summary>
    /// Gets the Later Three Kingdoms period (后三国时期; 900–936 CE).
    /// </summary>
    public KoreanDynastiesPeriodInfo LaterThreeKingdoms { get; } = new("후삼국", "后三国时期", "Later Three Kingdoms", 900, 936);

    /// <summary>
    /// Gets the Goryeo period (高丽王朝; 918–1392 CE).
    /// </summary>
    public KoreanDynastiesPeriodInfo Goryeo { get; } = new("고려", "高丽王朝", "Goryeo", 918, 1392);

    /// <summary>
    /// Gets the Joseon period (朝鲜王朝; 1392–1897 CE).
    /// </summary>
    public KoreanDynastiesPeriodInfo Joseon { get; } = new("조선", "朝鲜王朝", "Joseon", 1392, 1897);

    /// <summary>
    /// Gets the Korean Empire period (大韩帝国时期; 1897–1910 CE).
    /// </summary>
    public KoreanDynastiesPeriodInfo KoreanEmpire { get; } = new("대한제국", "大韩帝国时期", "Korean Empire", 1897, 1910);

    /// <summary>
    /// Gets the Japanese Colonial Period (日本殖民时期; 1910–1945 CE).
    /// </summary>
    public KoreanDynastiesPeriodInfo Japanese { get; } = new("일제강점기", "日本殖民时期", "Japanese Colonial Period", 1910, 1945);
}

/// <summary>
/// Provides historical periods associated with Vietnamese dynasties.
/// </summary>
public class VietnameseDynastiesPeriodCollection
{
    /// <summary>
    /// Gets the Early States period (Thời kỳ các quốc gia sơ kỳ / 早期国家时期; c. 1000–111 BCE).
    /// </summary>
    public VietnameseDynastiesPeriodInfo EarlyStates { get; } = new("Thời kỳ các quốc gia sơ kỳ", "早期国家时期", "Early States", -1000, -111);

    /// <summary>
    /// Gets the Northern Domination period (Thời kỳ Bắc thuộc / 北属时期; 111 BCE–939 CE).
    /// </summary>
    /// <remarks>This broad period includes intervals of local independence.</remarks>
    public VietnameseDynastiesPeriodInfo NorthernDomination { get; } = new("Thời kỳ Bắc thuộc", "北属时期", "Northern Domination", -111, 939);

    /// <summary>
    /// Gets the Independent and Autonomous period (Thời kỳ độc lập tự chủ / 自主时期; 939–1858 CE).
    /// </summary>
    /// <remarks>This broad period includes the Ming occupation of 1407–1427.</remarks>
    public VietnameseDynastiesPeriodInfo Independence { get; } = new("Thời kỳ độc lập tự chủ", "自主时期", "Independent and Autonomous Period", 939, 1858);

    /// <summary>
    /// Gets the French Colonial period (Thời kỳ Pháp thuộc / 法国殖民统治时期; 1858–1945 CE).
    /// </summary>
    /// <remarks>1858 marks the beginning of the French invasion, not the establishment of colonial rule throughout Vietnam.</remarks>
    public VietnameseDynastiesPeriodInfo FrenchColonial { get; } = new("Thời kỳ Pháp thuộc", "法国殖民统治时期", "French Colonial Period", 1858, 1945);
}

public static partial class Dynasties
{
    private static PostImperialChinaPeriodCollection? postImperialChinaPeriods;
    private static ImperialChinaDynastiesPeriodCollection? imperialChinaPeriods;
    private static KoreanDynastiesPeriodCollection? koreanPeriods;
    private static VietnameseDynastiesPeriodCollection? vietnamesePeriods;

    /// <summary>
    /// Gets the collection of Chinese historical periods.
    /// </summary>
    public static PostImperialChinaPeriodCollection PostImperialChinaPeriods
    {
        get
        {
            if (postImperialChinaPeriods is not null) return postImperialChinaPeriods;
            lock (periodsLock)
            {
                postImperialChinaPeriods ??= new PostImperialChinaPeriodCollection();
            }

            return postImperialChinaPeriods;
        }
    }

    /// <summary>
    /// Gets the collection of Chinese historical periods.
    /// </summary>
    public static ImperialChinaDynastiesPeriodCollection ImperialChinaPeriods
    {
        get
        {
            if (imperialChinaPeriods is not null) return imperialChinaPeriods;
            lock (periodsLock)
            {
                imperialChinaPeriods ??= new ImperialChinaDynastiesPeriodCollection();
            }

            return imperialChinaPeriods;
        }
    }

    /// <summary>
    /// Gets the collection of Korean historical periods.
    /// </summary>
    public static KoreanDynastiesPeriodCollection KoreanPeriods
    {
        get
        {
            if (koreanPeriods is not null) return koreanPeriods;
            lock (periodsLock)
            {
                koreanPeriods ??= new KoreanDynastiesPeriodCollection();
            }

            return koreanPeriods;
        }
    }

    /// <summary>
    /// Gets the collection of Vietnamese historical periods.
    /// </summary>
    public static VietnameseDynastiesPeriodCollection VietnamesePeriods
    {
        get
        {
            if (vietnamesePeriods is not null) return vietnamesePeriods;
            lock (periodsLock)
            {
                vietnamesePeriods ??= new VietnameseDynastiesPeriodCollection();
            }

            return vietnamesePeriods;
        }
    }
}
