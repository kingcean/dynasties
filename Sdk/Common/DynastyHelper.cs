using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Violty.Globalization;

public static partial class Dynasties
{
    /// <summary>
    /// Gets information instance for a reign title.
    /// </summary>
    /// <param name="cache">The cache of reign-title information.</param>
    /// <param name="locker">The lock object for thread safety.</param>
    /// <param name="creation">The function to create reign-title information.</param>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    internal static ReignTitleInfo<T> GetReignTitle<T>(Dictionary<T, ReignTitleInfo<T>> cache, Lock locker, Func<T, ReignTitleInfo<T>?> creation, T key)
        where T : struct, Enum
    {
        if (cache.TryGetValue(key, out var cached)) return cached;
        lock (locker)
        {
            if (cache.TryGetValue(key, out cached)) return cached;
            cached = creation(key) ?? throw CreateOutOfReignTitleException<T>(key.ToString());
            cache[key] = cached;
            return cached;
        }
    }

    /// <summary>
    /// Gets information instance for a reign title.
    /// </summary>
    /// <param name="cache">The cache of reign-title information.</param>
    /// <param name="locker">The lock object for thread safety.</param>
    /// <param name="creation">The function to create reign-title information.</param>
    /// <param name="list">The functiion to get all reign titles.</param>
    /// <param name="title">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentException">The reign title is empty or consists only of white-space characters.</exception>
    /// <exception cref="ArgumentNullException">The reign title is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    internal static ReignTitleInfo<T> GetReignTitle<T>(Dictionary<T, ReignTitleInfo<T>> cache, Lock locker, Func<T, ReignTitleInfo<T>?> creation, Func<IReadOnlyList<T>> list, string title)
         where T : struct, Enum
    {
        title = AssertReignTitle(title);
        var all = list();
        for (var i = all.Count - 1; i >= 0; i--)
        {
            var key = all[i];
            var info = GetReignTitle(cache, locker, creation, key);
            if (string.IsNullOrEmpty(info?.Name)) continue;
            if (info.Name.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                return info;
            }
        }

        throw CreateOutOfReignTitleException<T>(title);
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
