# Historical Dynasties and States

This library provides historical information about Chinese, Korean, and Vietnamese dynasties and states, including names, date ranges, and associated historical periods. It also includes reign-title catalogs for supported dynasties and information about attested states of the Zhou period.

Dates follow commonly used historical chronologies and may vary between sources. A year range is approximate and does not specify the exact day a reign title or period began or ended. BCE years are represented by negative numbers. Associated periods indicate chronological context and do not necessarily imply political subordination.

## Historical information

Use `Dynasties.GetDynasty` to look up a dynasty or state in the Sinosphere. Typed dynasty properties provide access to dynasty-specific information and, where available, reign titles. Vietnamese dynasties and periods are available through the corresponding Vietnamese collections. Use `Dynasties.GetFeudalState` to look up an attested Zhou-era state.

```csharp
var dynasty = Dynasties.GetDynasty(SinosphereDynastyNames.Ming);
var reignTitle = Dynasties.Ming.GetReignTitle(MingReignTitles.Hongwu);

Console.WriteLine($"{dynasty.HistoriographicalDesignation}: {dynasty.StartYear}–{dynasty.EndYear}");
Console.WriteLine($"{reignTitle.Name}: {reignTitle.StartYear}–{reignTitle.EndYear}");
```

Reign titles can also be looked up by name, such as `Dynasties.Ming.GetReignTitle("hongwu")` or `Dynasties.TaySon.GetReignTitle("Cảnh Thịnh")`. Chinese names and pinyin are supported; Vietnamese dynasties also accept Vietnamese names with or without diacritics. Romanized names are case-insensitive. If a name is shared by multiple reign titles, use an enum value to select a specific one.

## Reign-title calendar

`ReignTitlesCalendar<T>` represents Gregorian dates using a dynasty's reign titles as calendar eras. Create it with a dynasty information object that implements `IReignTitleFactory<T>`:

```csharp
var calendar = new ReignTitlesCalendar<MingReignTitles>(Dynasties.Ming);

var date = calendar.ToDateTime(
    1, 1, 1, 0, 0, 0, 0, (int)MingReignTitles.Hongwu);
Console.WriteLine(date.ToString("yyyy-MM-dd")); // 1368-01-01

var era = calendar.GetEra(date);
var eraYear = calendar.GetYear(date);
var title = calendar.GetReignTitle(date);
Console.WriteLine($"{title.Name}, year {eraYear}");
```

The calendar uses Gregorian months, days, and leap-year rules. Reign-title data has year precision, so this is a Gregorian calendar with reign-title eras, not a conversion to the historical lunar calendar. When multiple reign titles cover the same Gregorian year, `GetEra` and `GetReignTitle(DateTime)` select the one with the latest recorded start year; if those years tie, they select the era with the higher enum value. A date outside the supported range or not covered by an era is rejected. Years before 1 CE cannot be represented by `DateTime`.

## Dynasty enum values

`SinosphereDynastyNames` assigns explicit hexadecimal values to group dynasties and historical states. The higher digits generally indicate a major dynasty or period; lower digits distinguish phases, contemporary regimes, and related states. The grouping includes Korean and Vietnamese entries as well as Chinese dynasties and states.

- Major Chinese dynasties generally use `0x1000` steps, such as Qin (`0x5000`), Western Han (`0x6000`), Tang (`0xA000`), Ming (`0xE000`), and Qing (`0xF000`). The hundreds place also distinguishes phases and major regional regimes, such as Northern Song (`0xC000`), Southern Song (`0xC100`), Liao (`0xC200`), Goryeo (`0xC300`), and Dali (`0xC400`).
- Lower digits group related regimes within a period. For example, the Three Kingdoms use `0x6710`, `0x6720`, and `0x6730`; the Sixteen Kingdoms are grouped under `0x74xx`; and the Five Dynasties and Ten Kingdoms are grouped under `0xB0xx`.
- Korean and Vietnamese states use distinct slots within the wider groups. For example, Goguryeo, Baekje, and Silla use `0x6510`–`0x6530`, while Ngo, Dinh, and Early Le use `0xC500`, `0xC510`, and `0xC520`; Ho and Later Tran use `0xE200` and `0xE210`.
- Northern Yuan (`0xDF00`) and Southern Ming (`0xEF00`) use the `0xXF00` slot to indicate their continuity with Yuan and Ming, respectively. Some late-dynasty rebel regimes use `0xXEXX` values, such as Han Song (`0xDE01`), Great Shun (`0xEE01`), and Great Xi (`0xEE02`); others use different slots, such as Zhang Chu (`0x5F01`). Later Jin (后金) uses `0xEFFF`; it is distinct from the Later Jin of the Five Dynasties (后晋, `0xB003`).

The values are identifiers, not a strict chronological ordering or a general encoding of political status. Grouping by period does not imply political subordination, and individual entries may be exceptions; use the declared enum members rather than deriving values from neighboring entries.
