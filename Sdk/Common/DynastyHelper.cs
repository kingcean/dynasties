using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using Trivial.Text;

namespace Violty.Globalization;

internal delegate bool TryResolveReignTitle<T>(T key, out ReignTitleInfo<T>? info)
    where T : struct, Enum;

public static partial class Dynasties
{
    /// <summary>
    /// Gets information instance for a reign title.
    /// </summary>
    /// <param name="cache">The cache of reign-title information.</param>
    /// <param name="creation">The function to create reign-title information.</param>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    internal static ReignTitleInfo<T> GetReignTitle<T>(ConcurrentDictionary<T, ReignTitleInfo<T>> cache, Func<T, ReignTitleInfo<T>?> creation, T key)
        where T : struct, Enum
    {
        return cache.GetOrAdd(key, k => creation(k) ?? throw CreateOutOfReignTitleException<T>(k.ToString()));
    }

    /// <summary>
    /// Gets information instance for a reign title.
    /// </summary>
    /// <param name="cache">The cache of reign-title information.</param>
    /// <param name="creation">The function to create reign-title information.</param>
    /// <param name="list">The functiion to get all reign titles.</param>
    /// <param name="title">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentException">The reign title is empty or consists only of white-space characters.</exception>
    /// <exception cref="ArgumentNullException">The reign title is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    internal static ReignTitleInfo<T> GetReignTitle<T>(ConcurrentDictionary<T, ReignTitleInfo<T>> cache, Func<T, ReignTitleInfo<T>?> creation, Func<IReadOnlyList<T>> list, string title)
         where T : struct, Enum
    {
        title = AssertReignTitle(title);
        var all = list();
        for (var i = all.Count - 1; i >= 0; i--)
        {
            var key = all[i];
            var info = GetReignTitle(cache, creation, key);
            if (string.IsNullOrEmpty(info?.Name)) continue;
            if (info.Name.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                return info;
            }
        }

        throw CreateOutOfReignTitleException<T>(title);
    }

    /// <summary>
    /// Gets information instance for a reign title.
    /// </summary>
    /// <param name="cache">The cache of reign-title information.</param>
    /// <param name="creation">The function to create reign-title information.</param>
    /// <param name="key">The reign title to look up.</param>
    /// <param name="result">The requested reign-title information if found; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the reign title is found; otherwise, <see langword="false"/>.</returns>
    internal static bool TryGetReignTitle<T>(ConcurrentDictionary<T, ReignTitleInfo<T>> cache, Func<T, ReignTitleInfo<T>?> creation, T key, out ReignTitleInfo<T> result)
        where T : struct, Enum
    {
        if (cache.TryGetValue(key, out var cached))
        {
            result = cached;
            return true;
        }

        cached = creation(key);
        if (cached is null)
        {
            result = default!;
            return false;
        }

        result = cache.GetOrAdd(key, cached);
        return true;
    }

    internal static void AppendReignTitles<T>(JsonObjectNode json, IEnumerable<T> reginTitles, TryResolveReignTitle<T> resolve)
        where T : struct, Enum
    {
        var col = new JsonArrayNode();
        foreach (var key in reginTitles)
        {
            if (resolve(key, out var info) && !string.IsNullOrWhiteSpace(info?.Name))
            {
                col.Add(info);
            }
        }

        if (col.Count > 0)
            json.SetValue("reignTitles", col);
    }

    /// <summary>
    /// Asserts the reign title.
    /// </summary>
    /// <param name="title">The reign title to look up.</param>
    /// <returns>The reign title.</returns>
    /// <exception cref="ArgumentException">The reign title is empty or consists only of white-space characters.</exception>
    /// <exception cref="ArgumentNullException">The reign title is null.</exception>
    internal static string AssertReignTitle(string title)
    {
        if (title is null) throw new ArgumentNullException(nameof(title), "The reign title is null.");
        title = title.Trim();
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("The reign title is empty or consists only of white-space characters.", nameof(title));
        return title;
    }

    internal static string NormalizeVietnameseReignTitle(string title)
    {
        var normalized = AssertReignTitle(title).ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var result = new StringBuilder(normalized.Length);
        foreach (var character in normalized)
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character) == System.Globalization.UnicodeCategory.NonSpacingMark || char.IsWhiteSpace(character)) continue;
            result.Append(character == 'đ' ? 'd' : character);
        }

        return result.ToString();
    }

    /// <summary>
    /// Throws the out of argument range exception for unsupported reign title.
    /// </summary>
    /// <typeparam name="T">The type of reign title.</typeparam>
    /// <param name="title">The reign title.</param>
    /// <returns>The <see cref="ArgumentOutOfRangeException"/>.</returns>
    internal static ArgumentOutOfRangeException CreateOutOfReignTitleException<T>(string title)
        where T : struct, Enum
    {
        var s = $"The reign title {(string.IsNullOrWhiteSpace(title) ? "?" : title)} of {typeof(T).Name} is not supported.";
        return new ArgumentOutOfRangeException(s, new NotSupportedException(s));
    }
}
