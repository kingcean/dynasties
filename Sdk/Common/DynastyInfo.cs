using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using Trivial.Data;
using Trivial.Text;

namespace Violty.Globalization;

/// <summary>
/// The dynasty information.
/// </summary>
public abstract class BaseDynastyInfo : INamedYearsPeriodInfo, IJsonObjectHost
{
    /// <summary>
    /// Gets the name in the current UI language.
    /// </summary>
    string INamePropertyModel.Name => HistoriographicalDesignation;

    /// <summary>
    /// Gets the Chinese historiographical designation.
    /// </summary>
    public abstract string HistoriographicalDesignation { get; }

    /// <summary>
    /// Gets the starting year; negative values represent BCE.
    /// </summary>
    public abstract int StartYear { get; }

    /// <summary>
    /// Gets the ending year, or <see langword="null"/> if it continues to the present.
    /// </summary>
    public abstract int? EndYear { get; }

    /// <summary>
    /// Converts to JSON object.
    /// </summary>
    /// <returns>A JSON object.</returns>
    public virtual JsonObjectNode ToJson()
    {
        var obj = new JsonObjectNode();
        obj.SetValue("title", HistoriographicalDesignation);
        obj.SetValue("startYear", StartYear);
        if (EndYear.HasValue) obj.SetValue("endYear", EndYear.Value);
        return obj;
    }
}

/// <summary>
/// The factory of reign title of dynasty.
/// </summary>
/// <typeparam name="T">The type of reign title.</typeparam>
public interface IReignTitleFactory<T>
    where T : struct, Enum
{
    /// <summary>
    /// Gets all reign-title values supported by this dynasty.
    /// </summary>
    /// <remarks>The default returns all values of <typeparamref name="T"/>; override it when only a subset is supported.</remarks>
    /// <returns>The supported reign-title values in ascending numeric order.</returns>
    public IReadOnlyList<T> GetReignTitles() => Enum.GetValues<T>();

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public ReignTitleInfo<T> GetReignTitle(T key);

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="title">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentException">The reign title is empty or consists only of white-space characters.</exception>
    /// <exception cref="ArgumentNullException">The reign title is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public ReignTitleInfo<T> GetReignTitle(string title);
}
