using System;
using System.Collections.Generic;
using System.Text;

namespace Violty.Globalization;

/// <summary>
/// Represents a broad historical period associated with Chinese dynasties.
/// </summary>
public class ChineseCultureDynastiesPeriodInfo : BaseSinosphereDynastyInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChineseCultureDynastiesPeriodInfo"/> class.
    /// </summary>
    /// <remarks>The period continues to the present.</remarks>
    /// <param name="chineseName">The Chinese designation.</param>
    /// <param name="englishName">The English designation.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    public ChineseCultureDynastiesPeriodInfo(string chineseName, string englishName, int startYear)
    {
        HistoriographicalDesignationChinese = chineseName;
        HistoriographicalDesignationEnglish = englishName;
        StartYear = startYear;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ChineseCultureDynastiesPeriodInfo"/> class.
    /// </summary>
    /// <param name="chineseName">The Chinese designation.</param>
    /// <param name="englishName">The English designation.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    public ChineseCultureDynastiesPeriodInfo(string chineseName, string englishName, int startYear, int endYear)
        : this(chineseName, englishName, startYear)
    {
        EndYear = endYear;
    }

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
    /// Gets the ending year, or <see langword="null"/> if the period continues to the present.
    /// </summary>
    public override int? EndYear { get; }
}

/// <summary>
/// Represents a broad historical period associated with Korean dynasties.
/// </summary>
public class KoreanDynastiesPeriodInfo : ChineseCultureDynastiesPeriodInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KoreanDynastiesPeriodInfo"/> class.
    /// </summary>
    /// <remarks>The period continues to the present.</remarks>
    /// <param name="koreanName">The Korean designation.</param>
    /// <param name="chineseName">The Chinese designation.</param>
    /// <param name="englishName">The English designation.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    public KoreanDynastiesPeriodInfo(string koreanName, string chineseName, string englishName, int startYear)
        : base(chineseName, englishName, startYear)
    {
        HistoriographicalDesignationKorean = koreanName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KoreanDynastiesPeriodInfo"/> class.
    /// </summary>
    /// <param name="koreanName">The Korean designation.</param>
    /// <param name="chineseName">The Chinese designation.</param>
    /// <param name="englishName">The English designation.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    public KoreanDynastiesPeriodInfo(string koreanName, string chineseName, string englishName, int startYear, int endYear)
        : base(chineseName, englishName, startYear, endYear)
    {
        HistoriographicalDesignationKorean = koreanName;
    }

    /// <summary>
    /// Gets the Korean historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationKorean { get; }
}

/// <summary>
/// Represents a broad historical period associated with Vietnamese dynasties.
/// </summary>
public class VietnameseDynastiesPeriodInfo : ChineseCultureDynastiesPeriodInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VietnameseDynastiesPeriodInfo"/> class.
    /// </summary>
    /// <remarks>The period continues to the present.</remarks>
    /// <param name="vietnameseName">The Vietnamese designation.</param>
    /// <param name="chineseName">The Chinese designation.</param>
    /// <param name="englishName">The English designation.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    public VietnameseDynastiesPeriodInfo(string vietnameseName, string chineseName, string englishName, int startYear)
        : base(chineseName, englishName, startYear)
    {
        HistoriographicalDesignationVietnamese = vietnameseName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VietnameseDynastiesPeriodInfo"/> class.
    /// </summary>
    /// <param name="vietnameseName">The Vietnamese designation.</param>
    /// <param name="chineseName">The Chinese designation.</param>
    /// <param name="englishName">The English designation.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year; negative values represent BCE.</param>
    public VietnameseDynastiesPeriodInfo(string vietnameseName, string chineseName, string englishName, int startYear, int endYear)
        : base(chineseName, englishName, startYear, endYear)
    {
        HistoriographicalDesignationVietnamese = vietnameseName;
    }

    /// <summary>
    /// Gets the Vietnamese historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationVietnamese { get; }
}
