using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Sockets;
using System.Text;
using Trivial.Data;

namespace Violty.Globalization;

/// <summary>
/// Provides the common localized name and date range for dynasties and historical states of the Chinese empire sphere.
/// </summary>
public abstract class BaseSinosphereDynastyInfo : BaseDynastyInfo
{
    /// <summary>
    /// Gets the name in the current UI language.
    /// </summary>
    public override string Name 
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
            {
                "zh" or "ja" or "ko" or "mo" or "vi" or "ii" or "bod" => HistoriographicalDesignation,
                _ => HistoriographicalDesignationEnglish,
            };
        }
    }

    /// <summary>
    /// Gets the Chinese historiographical designation.
    /// </summary>
    public override string HistoriographicalDesignation => HistoriographicalDesignationChinese;

    /// <summary>
    /// Gets the Chinese historiographical designation.
    /// </summary>
    public abstract string HistoriographicalDesignationChinese { get; }

    /// <summary>
    /// Gets the English historiographical designation.
    /// </summary>
    public abstract string HistoriographicalDesignationEnglish { get; }
}

/// <summary>
/// Represents a dynasty or state in the scope of the Chinese empire sphere.
/// </summary>
public class SinosphereDynastyInfo : BaseSinosphereDynastyInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SinosphereDynastyInfo"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public SinosphereDynastyInfo(string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
    {
        HistoriographicalDesignationChinese = chineseName;
        HistoriographicalDesignationEnglish = englishName;
        OfficialName = officialName;
        StartYear = startYear;
        Periods = periods ?? [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SinosphereDynastyInfo"/> class.
    /// </summary>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public SinosphereDynastyInfo(string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : this(chineseName, englishName, officialName, startYear, periods)
    {
        EndYear = endYear;
    }

    /// <summary>
    /// Gets the historical periods associated with this dynasty or state.
    /// </summary>
    public IReadOnlyList<ChineseCultureDynastiesPeriodInfo> Periods { get; }

    /// <summary>
    /// Gets the official state or dynasty name.
    /// </summary>
    public string OfficialName { get; }

    /// <summary>
    /// Gets the Chinese historiographical designation.
    /// </summary>
    public override string HistoriographicalDesignationChinese { get; }

    /// <summary>
    /// Gets the English historiographical designation.
    /// </summary>
    public override string HistoriographicalDesignationEnglish { get; }

    /// <summary>
    /// Gets the starting year; negative values represent BCE.
    /// </summary>
    public override int StartYear { get; }

    /// <summary>
    /// Gets the ending year, or <see langword="null"/> if the dynasty or state continues to the present.
    /// </summary>
    public override int? EndYear { get; }
}

/// <summary>
/// Represents a Chinese dynasty or state and its associated historical periods.
/// </summary>
public class KoreanDynastyInfo : SinosphereDynastyInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KoreanDynastyInfo"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="koreanName">The Korean historiographical designation.</param>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public KoreanDynastyInfo(string koreanName, string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, periods)
    {
        HistoriographicalDesignationKorean = koreanName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KoreanDynastyInfo"/> class.
    /// </summary>
    /// <param name="koreanName">The Korean historiographical designation.</param>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public KoreanDynastyInfo(string koreanName, string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, endYear, periods)
    {
        HistoriographicalDesignationKorean = koreanName;
    }

    /// <summary>
    /// Gets the name in the current UI language.
    /// </summary>
    public override string Name
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
            {
                "ko" => HistoriographicalDesignationKorean,
                "zh" or "ja" or "mo" or "vi" or "ii" or "bod" => HistoriographicalDesignationChinese,
                _ => HistoriographicalDesignationEnglish,
            };
        }
    }

    /// <summary>
    /// Gets the Korean historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationKorean { get; }
}

/// <summary>
/// Represents a Chinese dynasty or state and its associated historical periods.
/// </summary>
public class VietnameseDynastyInfo : SinosphereDynastyInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VietnameseDynastyInfo"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="vietnameseName">The Vietnamese historiographical designation.</param>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public VietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, periods)
    {
        HistoriographicalDesignationVietnamese = vietnameseName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VietnameseDynastyInfo"/> class.
    /// </summary>
    /// <param name="vietnameseName">The Vietnamese historiographical designation.</param>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public VietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, endYear, periods)
    {
        HistoriographicalDesignationVietnamese = vietnameseName;
    }

    /// <summary>
    /// Gets the name in the current UI language.
    /// </summary>
    public override string Name
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
            {
                "vi" or "fr" => HistoriographicalDesignationVietnamese,
                "zh" or "ja" or "ko" or "mo" or "ii" or "bod" => HistoriographicalDesignationChinese,
                _ => HistoriographicalDesignationEnglish,
            };
        }
    }

    /// <summary>
    /// Gets the Vietnamese historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationVietnamese { get; }
}

/// <summary>
/// Represents a Vietnamese dynasty or state and its associated historical periods.
/// </summary>
public abstract class BaseVietnameseDynastyInfo<T> : VietnameseDynastyInfo, IReignTitleFactory<T>
    where T : struct, Enum
{
    private readonly Lock locker = new();
    private readonly Dictionary<T, ReignTitleInfo> reignTitles = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseVietnameseDynastyInfo{T}"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="vietnameseName">The Vietnamese historiographical designation.</param>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public BaseVietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(vietnameseName, chineseName, englishName, officialName, startYear, periods)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseVietnameseDynastyInfo{T}"/> class.
    /// </summary>
    /// <param name="vietnameseName">The Vietnamese historiographical designation.</param>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public BaseVietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(vietnameseName, chineseName, englishName, officialName, startYear, endYear, periods)
    {
    }

    /// <summary>
    /// Gets all reign-title values supported by this dynasty.
    /// </summary>
    /// <remarks>The default returns all values of <typeparamref name="T"/>; override it when only a subset is supported.</remarks>
    /// <returns>The supported reign-title values in ascending numeric order.</returns>
    public virtual IReadOnlyList<T> GetReignTitles() => Enum.GetValues<T>();

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public ReignTitleInfo GetReignTitle(T key)
    {
        if (reignTitles.TryGetValue(key, out var cached)) return cached;
        lock (locker)
        {
            if (reignTitles.TryGetValue(key, out cached)) return cached;
            cached = CreateReignTitle(key) ?? throw new ArgumentOutOfRangeException($"The reign title {key} of {typeof(T).Name} is not supported.");
            reignTitles[key] = cached;
            return cached;
        }
    }

    /// <summary>
    /// Creates information for a supported reign title.
    /// </summary>
    /// <param name="key">The reign title to create.</param>
    /// <returns>The reign-title information, or <see langword="null"/> if the title is not supported.</returns>
    protected abstract ReignTitleInfo? CreateReignTitle(T key);
}

/// <summary>
/// Represents a Chinese dynasty or state with reign-title information.
/// </summary>
/// <typeparam name="T">The reign-title enumeration.</typeparam>
public abstract class BaseChineseDynastyInfo<T> : SinosphereDynastyInfo, IReignTitleFactory<T>
    where T : struct, Enum
{
    private readonly Lock locker = new();
    private readonly Dictionary<T, ReignTitleInfo> reignTitles = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseChineseDynastyInfo{T}"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public BaseChineseDynastyInfo(string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, periods)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseChineseDynastyInfo{T}"/> class.
    /// </summary>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public BaseChineseDynastyInfo(string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, endYear, periods)
    {
    }

    /// <summary>
    /// Gets all reign-title values supported by this dynasty.
    /// </summary>
    /// <remarks>The default returns all values of <typeparamref name="T"/>; override it when only a subset is supported.</remarks>
    /// <returns>The supported reign-title values in ascending numeric order.</returns>
    public virtual IReadOnlyList<T> GetReignTitles() => Enum.GetValues<T>();

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public ReignTitleInfo GetReignTitle(T key)
    {
        if (reignTitles.TryGetValue(key, out var cached)) return cached;
        lock (locker)
        {
            if (reignTitles.TryGetValue(key, out cached)) return cached;
            cached = CreateReignTitle(key) ?? throw new ArgumentOutOfRangeException($"The reign title {key} of {typeof(T).Name} is not supported.");
            reignTitles[key] = cached;
            return cached;
        }
    }

    /// <summary>
    /// Creates information for a supported reign title.
    /// </summary>
    /// <param name="key">The reign title to create.</param>
    /// <returns>The reign-title information, or <see langword="null"/> if the title is not supported.</returns>
    protected abstract ReignTitleInfo? CreateReignTitle(T key);
}

/// <summary>
/// Represents a Manchu dynasty or state and its associated historical periods.
/// </summary>
public abstract class BaseManchuDynastyInfo<T> : BaseChineseDynastyInfo<T>
    where T : struct, Enum
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BaseManchuDynastyInfo{T}"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="manchuName">The Manchu official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public BaseManchuDynastyInfo(string chineseName, string englishName, string officialName, string manchuName, int startYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, periods)
    {
        OfficialNameManchu = manchuName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseManchuDynastyInfo{T}"/> class.
    /// </summary>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="manchuName">The Manchu official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public BaseManchuDynastyInfo(string chineseName, string englishName, string officialName, string manchuName, int startYear, int endYear, IReadOnlyList<ChineseCultureDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, endYear, periods)
    {
        OfficialNameManchu = manchuName;
    }

    /// <summary>
    /// Gets the official state or dynasty name in Manchu.
    /// </summary>
    public string OfficialNameManchu { get; }
}

/// <summary>
/// Provides dynasty information and Zhou-era phase details for a feudal state.
/// </summary>
public class ZhouFeudalStateInfo : SinosphereDynastyInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ZhouFeudalStateInfo"/> class.
    /// </summary>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="period">The Zhou phases associated with the state.</param>
    public ZhouFeudalStateInfo(string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<ZhouPeriod> period)
        : base(chineseName, englishName, officialName, startYear, endYear, [Dynasties.ChinesePeriods.Zhou])
    {
        ZhouPeriods = period ?? [];
    }

    /// <summary>
    /// Gets the Zhou historical phases associated with this state.
    /// </summary>
    public IReadOnlyList<ZhouPeriod> ZhouPeriods { get; }
}
