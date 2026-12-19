using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Trivial.Data;
using Trivial.Reflection;

namespace Violty.Globalization;

/// <summary>
/// Represents a reign title and its historical year range.
/// </summary>
public class ReignTitleInfo : INamedYearsPeriodInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReignTitleInfo"/> class.
    /// </summary>
    public ReignTitleInfo()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReignTitleInfo"/> class.
    /// </summary>
    /// <param name="name">The name of the reign title.</param>
    /// <param name="startYear">The starting year; negative values represent BCE.</param>
    /// <param name="endYear">The ending year, or <see langword="null"/> if it continues to the present.</param>
    public ReignTitleInfo(string name, int startYear, int? endYear)
    {
        Name = name;
        StartYear = startYear;
        EndYear = endYear;
    }

    /// <inheritdoc />
    public string Name { get; set; }

    /// <summary>
    /// Gets the starting year; negative values represent BCE.
    /// </summary>
    public int StartYear { get; }

    /// <summary>
    /// Gets the ending year, or <see langword="null"/> if the reign title continues to the present.
    /// </summary>
    public int? EndYear { get; }
}

/// <summary>
/// Provides reign-title information.
/// </summary>
/// <typeparam name="T">The reign-title enumeration.</typeparam>
public abstract class BaseReignTitleInfoFactory<T> : IReignTitleFactory<T>
    where T : struct, Enum
{
    private readonly Lock locker = new();
    private readonly Dictionary<T, ReignTitleInfo> cache = new();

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
        if (cache.TryGetValue(key, out var cached)) return cached;
        lock (locker)
        {
            if (cache.TryGetValue(key, out cached)) return cached;
            cached = CreateReignTitle(key) ?? throw new ArgumentOutOfRangeException($"The reign title {key} of {typeof(T).Name} is not supported.");
            cache[key] = cached;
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
