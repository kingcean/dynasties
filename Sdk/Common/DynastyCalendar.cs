using System.Globalization;

namespace Violty.Globalization;

/// <summary>
/// Represents Gregorian dates using a dynasty's reign titles as calendar eras.
/// </summary>
/// <typeparam name="T">The reign-title enumeration.</typeparam>
/// <remarks>Era boundaries have year precision. If multiple reign titles overlap a Gregorian year, <see cref="GetEra(DateTime)"/> selects the era with the latest starting year, breaking ties by the highest era value. This does not identify the actual transition date. Years before 1 CE cannot be represented by <see cref="DateTime"/>.</remarks>
public class ReignTitlesCalendar<T> : GregorianCalendar
    where T : struct, Enum
{
    private readonly IReignTitleFactory<T> factory;
    private readonly EraInfo[] eraInfos;
    private readonly int[] eras;
    private readonly DateTime minSupportedDateTime;
    private readonly DateTime maxSupportedDateTime;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReignTitlesCalendar{T}"/> class.
    /// </summary>
    /// <param name="factory">The reign-title factory supplying this calendar's eras.</param>
    /// <exception cref="ArgumentNullException">The factory is null.</exception>
    /// <exception cref="ArgumentException">The factory has no eras representable by <see cref="DateTime"/>, contains duplicate era values, or returns invalid date ranges.</exception>
    public ReignTitlesCalendar(IReignTitleFactory<T> factory)
    {
        this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
        var keys = factory.GetReignTitles() ?? throw new ArgumentException("The reign-title factory returned a null era list.", nameof(factory));
        if (keys.Count == 0) throw new ArgumentException("The reign-title factory must provide at least one era.", nameof(factory));

        var entries = new List<EraInfo>(keys.Count);
        var seen = new HashSet<int>();
        foreach (var key in keys)
        {
            var era = Convert.ToInt32(key, CultureInfo.InvariantCulture);
            if (era == CurrentEra || !seen.Add(era)) throw new ArgumentException("Era values must be unique and cannot use Calendar.CurrentEra.", nameof(factory));

            var info = factory.GetReignTitle(key);
            var endYear = info.EndYear ?? 9999;
            if (info.StartYear > endYear) throw new ArgumentException($"The date range for era {key} is invalid.", nameof(factory));
            entries.Add(new EraInfo(key, era, info, Math.Max(1, info.StartYear), Math.Min(9999, endYear)));
        }

        eraInfos = [.. entries.OrderBy(item => item.Era)];
        eras = [.. eraInfos.OrderByDescending(item => item.Era).Select(item => item.Era)];
        var representable = eraInfos.Where(item => item.StartGregorianYear <= item.EndGregorianYear).ToArray();
        if (representable.Length == 0) throw new ArgumentException("The reign-title factory has no eras within the Gregorian DateTime range.", nameof(factory));
        minSupportedDateTime = new DateTime(representable.Min(item => item.StartGregorianYear), 1, 1);
        maxSupportedDateTime = new DateTime(representable.Max(item => item.EndGregorianYear), 12, 31, 23, 59, 59, 999);
    }

    /// <inheritdoc />
    public override int[] Eras => [.. eras];

    /// <inheritdoc />
    public override DateTime MinSupportedDateTime => minSupportedDateTime;

    /// <inheritdoc />
    public override DateTime MaxSupportedDateTime => maxSupportedDateTime;

    /// <summary>
    /// Gets all reign-title values supported by this dynasty.
    /// </summary>
    /// <returns>The supported reign-title values in ascending numeric order.</returns>
    public IReadOnlyList<T> GetReignTitles()
        => factory.GetReignTitles();

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public ReignTitleInfo<T> GetReignTitle(T key)
        => factory.GetReignTitle(key);

    /// <summary>
    /// Gets information for a reign title.
    /// </summary>
    /// <param name="title">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public ReignTitleInfo<T> GetReignTitle(string title)
        => factory.GetReignTitle(title);

    /// <summary>
    /// Gets the reign-title information for a Gregorian date.
    /// </summary>
    /// <param name="time">The date to look up.</param>
    /// <returns>The reign-title information for the era selected by <see cref="GetEra(DateTime)"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The date is outside the supported range or is not covered by an era.</exception>
    public ReignTitleInfo<T> GetReignTitle(DateTime time)
        => factory.GetReignTitle(GetEraInfo(GetEra(time)).Key);

    /// <inheritdoc />
    public override int GetEra(DateTime time)
    {
        ValidateDate(time);
        EraInfo? latest = null;
        foreach (var item in eraInfos)
        {
            if (item.ContainsYear(time.Year) && (latest is null
                || item.Info.StartYear > latest.Info.StartYear
                || (item.Info.StartYear == latest.Info.StartYear && item.Era > latest.Era)))
            {
                latest = item;
            }
        }

        return latest?.Era ?? throw new ArgumentOutOfRangeException(nameof(time), time, "The date is not covered by a reign-title era.");
    }

    /// <inheritdoc />
    public override int GetYear(DateTime time)
    {
        var era = GetEra(time);
        var entry = GetEraInfo(era);
        return checked(time.Year - entry.Info.StartYear + 1);
    }

    /// <inheritdoc />
    public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
    {
        var entry = GetEraInfo(era);
        var gregorianYear = GetGregorianYear(year, entry);
        return base.ToDateTime(gregorianYear, month, day, hour, minute, second, millisecond, ADEra);
    }

    /// <inheritdoc />
    public override int GetDaysInMonth(int year, int month, int era)
        => base.GetDaysInMonth(GetGregorianYear(year, GetEraInfo(era)), month, ADEra);

    /// <inheritdoc />
    public override int GetDaysInMonth(int year, int month)
        => GetDaysInMonth(year, month, CurrentEra);

    /// <inheritdoc />
    public override int GetDaysInYear(int year, int era)
        => base.GetDaysInYear(GetGregorianYear(year, GetEraInfo(era)), ADEra);

    /// <inheritdoc />
    public override int GetDaysInYear(int year)
        => GetDaysInYear(year, CurrentEra);

    /// <inheritdoc />
    public override int GetMonthsInYear(int year, int era)
    {
        _ = GetGregorianYear(year, GetEraInfo(era));
        return 12;
    }

    /// <inheritdoc />
    public override int GetMonthsInYear(int year)
        => GetMonthsInYear(year, CurrentEra);

    /// <inheritdoc />
    public override bool IsLeapYear(int year, int era)
        => base.IsLeapYear(GetGregorianYear(year, GetEraInfo(era)), ADEra);

    /// <inheritdoc />
    public override bool IsLeapYear(int year)
        => IsLeapYear(year, CurrentEra);

    /// <inheritdoc />
    public override bool IsLeapDay(int year, int month, int day, int era)
        => base.IsLeapDay(GetGregorianYear(year, GetEraInfo(era)), month, day, ADEra);

    /// <inheritdoc />
    public override bool IsLeapDay(int year, int month, int day)
        => IsLeapDay(year, month, day, CurrentEra);

    /// <inheritdoc />
    public override bool IsLeapMonth(int year, int month, int era)
        => base.IsLeapMonth(GetGregorianYear(year, GetEraInfo(era)), month, ADEra);

    /// <inheritdoc />
    public override bool IsLeapMonth(int year, int month)
        => IsLeapMonth(year, month, CurrentEra);

    /// <inheritdoc />
    public override int GetLeapMonth(int year, int era)
        => base.GetLeapMonth(GetGregorianYear(year, GetEraInfo(era)), ADEra);

    /// <inheritdoc />
    public override int GetLeapMonth(int year)
        => GetLeapMonth(year, CurrentEra);

    private EraInfo GetEraInfo(int era)
    {
        if (era == CurrentEra)
        {
            if (eraInfos.Length == 0) throw new InvalidOperationException("The calendar has no eras.");
            era = eras[0];
        }

        foreach (var item in eraInfos)
        {
            if (item.Era == era) return item;
        }

        throw new ArgumentOutOfRangeException(nameof(era), era, "The era is not supported by this calendar.");
    }

    private int GetGregorianYear(int year, EraInfo era)
    {
        if (year < 1) throw new ArgumentOutOfRangeException(nameof(year), year, "Era years must be positive.");
        var gregorianYear = (long)year + era.Info.StartYear - 1;
        if (gregorianYear < era.StartGregorianYear || gregorianYear > era.EndGregorianYear)
        {
            throw new ArgumentOutOfRangeException(nameof(year), year, $"The era year is outside the supported range for {era.Key}.");
        }

        return (int)gregorianYear;
    }

    private void ValidateDate(DateTime time)
    {
        if (time < minSupportedDateTime || time > maxSupportedDateTime)
        {
            throw new ArgumentOutOfRangeException(nameof(time), time, "The date is outside the supported range of this calendar.");
        }
    }

    private sealed record EraInfo(T Key, int Era, ReignTitleInfo Info, int StartGregorianYear, int EndGregorianYear)
    {
        public bool ContainsYear(int year) => year >= StartGregorianYear && year <= EndGregorianYear;
    }
}
