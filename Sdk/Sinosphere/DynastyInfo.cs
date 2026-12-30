using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Sockets;
using System.Text;
using System.Text.Json.Serialization;
using Trivial.Data;
using Trivial.Text;

namespace Violty.Globalization;

/// <summary>
/// Provides the common localized name and date range for dynasties and historical states of the Chinese empire sphere.
/// </summary>
public abstract class BaseSinosphereDynastyInfo : BaseDynastyInfo
{
    private readonly Dictionary<string, string> localizedHistoriographicalDesignationMap = [];

    /// <summary>
    /// Gets the historiographical designation in the current UI language.
    /// </summary>
    public override string HistoriographicalDesignation
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return localizedHistoriographicalDesignationMap.TryGetValue(lang, out var s) && !string.IsNullOrWhiteSpace(s)
                ? s
                : lang switch
                {
                    "zh" or "ja" or "ko" or "mn" or "vi" or "ii" or "bod" => HistoriographicalDesignationChinese,
                    _ => HistoriographicalDesignationEnglish,
                };
        }
    }

    /// <summary>
    /// Gets the Chinese historiographical designation.
    /// </summary>
    public abstract string HistoriographicalDesignationChinese { get; }

    /// <summary>
    /// Gets the English historiographical designation.
    /// </summary>
    public abstract string HistoriographicalDesignationEnglish { get; }

    /// <inheritdoc />
    public override JsonObjectNode ToJson()
    {
        var obj = base.ToJson();
        foreach (var prop in localizedHistoriographicalDesignationMap)
        {
            if (string.IsNullOrWhiteSpace(prop.Key) || string.IsNullOrWhiteSpace(prop.Value)) continue;
            obj.SetValue($"title#{prop.Key.Trim().Replace(" ", string.Empty)}", prop.Value);
        }

        if (!string.IsNullOrWhiteSpace(HistoriographicalDesignationChinese))
            obj.SetValue("title#zh", HistoriographicalDesignationChinese);
        if (!string.IsNullOrWhiteSpace(HistoriographicalDesignationEnglish))
            obj.SetValue("title#en", HistoriographicalDesignationEnglish);
        RegisterHistoriographicalDesignation(obj);
        return obj;
    }

    /// <summary>
    /// Registers the localized historiographical designations.
    /// </summary>
    /// <param name="languageCode">The two-letter ISO language code.</param>
    /// <param name="designation">The localized historiographical designation.</param>
    protected void RegisterHistoriographicalDesignation(string languageCode, string designation)
    {
        if (string.IsNullOrWhiteSpace(languageCode) || string.IsNullOrWhiteSpace(designation)) return;
        localizedHistoriographicalDesignationMap[languageCode] = designation;
    }

    /// <summary>
    /// Registers the localized historiographical designations.
    /// </summary>
    /// <param name="json">The JSON object to register the designations with.</param>
    protected virtual void RegisterHistoriographicalDesignation(JsonObjectNode json)
    {
    }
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
    public SinosphereDynastyInfo(string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public SinosphereDynastyInfo(string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
        : this(chineseName, englishName, officialName, startYear, periods)
    {
        EndYear = endYear;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SinosphereDynastyInfo"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="otherLanguageNames">The historiographical designations in other languages.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public SinosphereDynastyInfo(string chineseName, string englishName, IDictionary<string, string> otherLanguageNames, string officialName, int startYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
    {
        HistoriographicalDesignationChinese = chineseName;
        HistoriographicalDesignationEnglish = englishName;
        OfficialName = officialName;
        StartYear = startYear;
        Periods = periods ?? [];
        if (otherLanguageNames is null) return;
        foreach (var kv in otherLanguageNames)
        {
            if (!string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                RegisterHistoriographicalDesignation(kv.Key, kv.Value);
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SinosphereDynastyInfo"/> class.
    /// </summary>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="otherLanguageNames">The historiographical designations in other languages.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public SinosphereDynastyInfo(string chineseName, string englishName, IDictionary<string, string> otherLanguageNames, string officialName, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
        : this(chineseName, englishName, otherLanguageNames, officialName, startYear, periods)
    {
        EndYear = endYear;
    }

    /// <summary>
    /// Gets the historical periods associated with this dynasty or state.
    /// </summary>
    public IReadOnlyList<SinosphereDynastiesPeriodInfo> Periods { get; }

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

    /// <inheritdoc />
    public override JsonObjectNode ToJson()
    {
        var obj = base.ToJson();
        if (!string.IsNullOrWhiteSpace(OfficialName))
            obj.SetValue("officialName", OfficialName);
        if (Periods is not null)
            obj.SetValue("periods", Periods);
        return obj;
    }
}

/// <summary>
/// Represents a Korean dynasty or state and its associated historical periods.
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
    public KoreanDynastyInfo(string koreanName, string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public KoreanDynastyInfo(string koreanName, string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, endYear, periods)
    {
        HistoriographicalDesignationKorean = koreanName;
    }

    /// <inheritdoc />
    public override string HistoriographicalDesignation
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
            {
                "ko" => HistoriographicalDesignationKorean,
                "zh" or "ja" or "mn" or "vi" or "ii" or "bod" => HistoriographicalDesignationChinese,
                _ => HistoriographicalDesignationEnglish,
            };
        }
    }

    /// <summary>
    /// Gets the Korean historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationKorean { get; }

    /// <inheritdoc />
    protected override void RegisterHistoriographicalDesignation(JsonObjectNode json)
    {
        if (!string.IsNullOrWhiteSpace(HistoriographicalDesignationKorean))
            json.SetValue("title#ko", HistoriographicalDesignationKorean);
    }
}

/// <summary>
/// Represents a Vietnamese dynasty or state and its associated historical periods.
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
    public VietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public VietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, endYear, periods)
    {
        HistoriographicalDesignationVietnamese = vietnameseName;
    }

    /// <inheritdoc />
    public override string HistoriographicalDesignation
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
            {
                "vi" or "fr" => HistoriographicalDesignationVietnamese,
                "zh" or "ja" or "ko" or "mn" or "ii" or "bod" => HistoriographicalDesignationChinese,
                _ => HistoriographicalDesignationEnglish,
            };
        }
    }

    /// <summary>
    /// Gets the Vietnamese historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationVietnamese { get; }

    /// <inheritdoc />
    protected override void RegisterHistoriographicalDesignation(JsonObjectNode json)
    {
        if (string.IsNullOrWhiteSpace(HistoriographicalDesignationVietnamese)) return;
        json.SetValue("title#vi", HistoriographicalDesignationVietnamese);
        json.SetValue("title#fr", HistoriographicalDesignationVietnamese);
    }
}

/// <summary>
/// Represents a Vietnamese dynasty or state and its associated historical periods.
/// </summary>
public abstract class BaseVietnameseDynastyInfo<T> : VietnameseDynastyInfo, IReignTitleFactory<T>
    where T : struct, Enum
{
    private readonly ConcurrentDictionary<T, ReignTitleInfo<T>> reignTitles = new();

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
    public BaseVietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public BaseVietnameseDynastyInfo(string vietnameseName, string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public ReignTitleInfo<T> GetReignTitle(T key)
        => Dynasties.GetReignTitle(reignTitles, CreateReignTitle, key);

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="title">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentException">The reign title is empty or consists only of white-space characters.</exception>
    /// <exception cref="ArgumentNullException">The reign title is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public virtual ReignTitleInfo<T> GetReignTitle(string title)
        => Dynasties.GetReignTitle(reignTitles, CreateReignTitle, GetReignTitles, title);

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <param name="result">The requested reign-title information if found; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the reign title is found; otherwise, <see langword="false"/>.</returns>
    public bool TryGetReignTitle(T key, out ReignTitleInfo<T> result)
        => Dynasties.TryGetReignTitle(reignTitles, CreateReignTitle, key, out result);

    /// <inheritdoc />
    public override JsonObjectNode ToJson()
    {
        var obj = base.ToJson();
        Dynasties.AppendReignTitles(obj, GetReignTitles(), TryGetReignTitle);
        return obj;
    }

    /// <summary>
    /// Creates information for a supported reign title.
    /// </summary>
    /// <param name="key">The reign title to create.</param>
    /// <returns>The reign-title information, or <see langword="null"/> if the title is not supported.</returns>
    protected abstract ReignTitleInfo<T>? CreateReignTitle(T key);
}

/// <summary>
/// Represents a Chinese dynasty or state with reign-title information.
/// </summary>
/// <typeparam name="T">The reign-title enumeration.</typeparam>
public abstract class BaseChineseDynastyInfo<T> : SinosphereDynastyInfo, IReignTitleFactory<T>
    where T : struct, Enum
{
    private readonly ConcurrentDictionary<T, ReignTitleInfo<T>> reignTitles = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseChineseDynastyInfo{T}"/> class.
    /// </summary>
    /// <remarks>The dynasty or state continues to the present.</remarks>
    /// <param name="chineseName">The Chinese historiographical designation.</param>
    /// <param name="englishName">The English historiographical designation.</param>
    /// <param name="officialName">The official state or dynasty name.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="periods">The historical periods associated with this dynasty or state.</param>
    public BaseChineseDynastyInfo(string chineseName, string englishName, string officialName, int startYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public BaseChineseDynastyInfo(string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public ReignTitleInfo<T> GetReignTitle(T key)
        => Dynasties.GetReignTitle(reignTitles, CreateReignTitle, key);

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="title">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentException">The reign title is empty or consists only of white-space characters.</exception>
    /// <exception cref="ArgumentNullException">The reign title is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public virtual ReignTitleInfo<T> GetReignTitle(string title)
        => Dynasties.GetReignTitle(reignTitles, CreateReignTitle, GetReignTitles, title);

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <param name="result">The requested reign-title information if found; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the reign title is found; otherwise, <see langword="false"/>.</returns>
    public bool TryGetReignTitle(T key, out ReignTitleInfo<T> result)
        => Dynasties.TryGetReignTitle(reignTitles, CreateReignTitle, key, out result);

    /// <inheritdoc />
    public override JsonObjectNode ToJson()
    {
        var obj = base.ToJson();
        Dynasties.AppendReignTitles(obj, GetReignTitles(), TryGetReignTitle);
        return obj;
    }

    /// <summary>
    /// Creates information for a supported reign title.
    /// </summary>
    /// <param name="key">The reign title to create.</param>
    /// <returns>The reign-title information, or <see langword="null"/> if the title is not supported.</returns>
    protected abstract ReignTitleInfo<T>? CreateReignTitle(T key);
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
    public BaseManchuDynastyInfo(string chineseName, string englishName, string officialName, string manchuName, int startYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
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
    public BaseManchuDynastyInfo(string chineseName, string englishName, string officialName, string manchuName, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods)
        : base(chineseName, englishName, officialName, startYear, endYear, periods)
    {
        OfficialNameManchu = manchuName;
    }

    /// <summary>
    /// Gets the official state or dynasty name in Manchu.
    /// </summary>
    public string OfficialNameManchu { get; }

    /// <inheritdoc />
    public override JsonObjectNode ToJson()
    {
        var obj = base.ToJson();
        if (!string.IsNullOrWhiteSpace(OfficialNameManchu))
            obj.SetValue("officialName#mnc", OfficialNameManchu);
        return obj;
    }
}

/// <summary>
/// Represents a Mongol Ulus and its associated historical periods.
/// </summary>
/// <param name="chineseName">The Chinese historiographical designation.</param>
/// <param name="englishName">The English historiographical designation.</param>
/// <param name="mongolianCyrillicName">The Mongolian Cyrillic historiographical designation.</param>
/// <param name="officialNameChinese">The official state or dynasty name in Chinese.</param>
/// <param name="officialNameMongolianCyrillic">The official state or dynasty name in Mongolian Cyrillic.</param>
/// <param name="startYear">The starting year; negative values represent BCE.</param>
/// <param name="endYear">The ending year; negative values represent BCE.</param>
/// <param name="periods">The historical periods associated with this dynasty or state.</param>
public class MongolKhanateInfo(string chineseName, string englishName, string mongolianCyrillicName, string officialNameChinese, string officialNameMongolianCyrillic, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods) : SinosphereDynastyInfo(chineseName, englishName, officialNameChinese, startYear, endYear, periods)
{
    /// <inheritdoc />
    public override string HistoriographicalDesignation
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
            {
                "zh" or "ja" or "ko" or "vi" or "ii" or "bod" => HistoriographicalDesignationChinese,
                "mn" or "ru" => HistoriographicalDesignationMongolianCyrillic,
                _ => HistoriographicalDesignationEnglish,
            };
        }
    }

    /// <summary>
    /// Gets the Mongolian Cyrillic historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationMongolianCyrillic { get; } = mongolianCyrillicName;

    /// <summary>
    /// Gets the official state or dynasty name in Mongolian Cyrillic.
    /// </summary>
    public string OfficialNameMongolianCyrillic { get; } = officialNameMongolianCyrillic;

    /// <inheritdoc />
    public override JsonObjectNode ToJson()
    {
        var obj = base.ToJson();
        if (!string.IsNullOrWhiteSpace(OfficialNameMongolianCyrillic))
            obj.SetValue("officialName#mn", OfficialNameMongolianCyrillic);
        return obj;
    }

    /// <inheritdoc />
    protected override void RegisterHistoriographicalDesignation(JsonObjectNode json)
    {
        if (!string.IsNullOrWhiteSpace(HistoriographicalDesignationMongolianCyrillic))
            json.SetValue("title#mn", HistoriographicalDesignationMongolianCyrillic);
    }
}

/// <summary>
/// Represents a Mongol Ulus and its associated historical periods.
/// </summary>
/// <param name="chineseName">The Chinese historiographical designation.</param>
/// <param name="chineseName2">The Chinese historiographical designation.</param>
/// <param name="englishName">The English historiographical designation.</param>
/// <param name="mongolianCyrillicName">The Mongolian Cyrillic historiographical designation.</param>
/// <param name="persianName">The Persian historiographical designation.</param>
/// <param name="officialNameChinese">The official state or dynasty name in Chinese.</param>
/// <param name="officialNameEnglish">The official state or dynasty name in English.</param>
/// <param name="officialNameMongolianCyrillic">The official state or dynasty name in Mongolian Cyrillic.</param>
/// <param name="officialNamePersian">The official state or dynasty name in Persian.</param>
/// <param name="officialNamePersianTransliteration">The official state or dynasty name in the Latin transliteration of the Persian form.</param>
/// <param name="startYear">The starting year; negative values represent BCE.</param>
/// <param name="endYear">The ending year; negative values represent BCE.</param>
/// <param name="periods">The historical periods associated with this dynasty or state.</param>
public class MongolUlusInfo(string chineseName, string? chineseName2, string englishName, string mongolianCyrillicName, string persianName, string officialNameChinese, string officialNameEnglish, string officialNameMongolianCyrillic, string officialNamePersian, string officialNamePersianTransliteration, int startYear, int endYear, IReadOnlyList<SinosphereDynastiesPeriodInfo> periods) : MongolKhanateInfo(chineseName, englishName, mongolianCyrillicName, officialNameChinese, officialNameMongolianCyrillic, startYear, endYear, periods)
{
    /// <inheritdoc />
    public override string HistoriographicalDesignation
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
            {
                "zh" or "ja" or "ko" or "vi" or "ii" or "bod" => HistoriographicalDesignationChinese,
                "mn" or "ru" => HistoriographicalDesignationMongolianCyrillic,
                "fa" => HistoriographicalDesignationPersian,
                _ => HistoriographicalDesignationEnglish,
            };
        }
    }

    /// <summary>
    /// Gets the alternative Chinese historiographical designation.
    /// </summary>
    public string? AlternativeHistoriographicalDesignationChinese { get; } = chineseName2;

    /// <summary>
    /// Gets the official state or dynasty name in English.
    /// </summary>
    public string OfficialNameEnglish { get; } = officialNameEnglish;

    /// <summary>
    /// Gets the official state or dynasty name in Persian.
    /// </summary>
    public string OfficialNamePersian { get; } = officialNamePersian;

    /// <summary>
    /// Gets the official state or dynasty name in the Latin transliteration of the Persian form.
    /// </summary>
    public string OfficialNamePersianTransliteration { get; } = officialNamePersianTransliteration;

    /// <summary>
    /// Gets the Persian historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationPersian { get; } = persianName;

    /// <inheritdoc />
    protected override void RegisterHistoriographicalDesignation(JsonObjectNode json)
    {
        if (!string.IsNullOrWhiteSpace(HistoriographicalDesignationMongolianCyrillic))
            json.SetValue("title#mn", HistoriographicalDesignationMongolianCyrillic);
        if (!string.IsNullOrWhiteSpace(HistoriographicalDesignationPersian))
            json.SetValue("title#fa", HistoriographicalDesignationPersian);
        if (!string.IsNullOrWhiteSpace(OfficialNamePersian))
            json.SetValue("officialName#fa", OfficialNamePersian);
        if (!string.IsNullOrWhiteSpace(OfficialNameEnglish))
            json.SetValue("officialName#en", OfficialNameEnglish);
    }
}

/// <summary>
/// Provides dynasty information and Zhou-era phase details for a feudal state.
/// </summary>
/// <param name="chineseName">The Chinese historiographical designation.</param>
/// <param name="englishName">The English historiographical designation.</param>
/// <param name="officialName">The official state name.</param>
/// <param name="startYear">The starting year; negative values represent BCE.</param>
/// <param name="endYear">The ending year; negative values represent BCE.</param>
/// <param name="period">The Zhou phases associated with the state.</param>
public class ZhouFeudalStateInfo(string chineseName, string englishName, string officialName, int startYear, int endYear, IReadOnlyList<ZhouPeriod> period) : SinosphereDynastyInfo(chineseName, englishName, officialName, startYear, endYear, [Dynasties.ImperialChinaPeriods.Zhou])
{
    /// <summary>
    /// Gets the Zhou historical phases associated with this state.
    /// </summary>
    public IReadOnlyList<ZhouPeriod> ZhouPeriods { get; } = period ?? [];

    /// <inheritdoc />
    public override JsonObjectNode ToJson()
    {
        var obj = base.ToJson();
        if (ZhouPeriods is null) return obj;
        var col = new JsonArrayNode();
        foreach (var period in ZhouPeriods)
        {
            col.Add(period.ToString());
        }

        obj.SetValue("zhouPeriods", col);
        return obj;
    }
}
