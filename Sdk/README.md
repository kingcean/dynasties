# Historical Dynasties and States

This library provides historical information about Chinese, Korean, and Vietnamese dynasties and states, and selected dynasties of Rome, the Germanic peoples, Germany, Britain, France, Iberia, the Nordic region, and Rus' and Russia, including names and date ranges. It also includes reign-title catalogs for supported dynasties.

Dates follow commonly used historical chronologies and may vary between sources. A year range is approximate and does not specify the exact day a reign title or period began or ended. BCE years are represented by negative numbers. Associated periods indicate chronological context and do not necessarily imply political subordination.

## Historical information

Use `Dynasties.GetDynasty` to look up a dynasty or state in the Sinosphere. Typed dynasty properties provide access to dynasty-specific information and, where available, reign titles. Vietnamese dynasties and periods are available through the corresponding Vietnamese collections.

```csharp
var dynasty = Dynasties.GetDynasty(SinosphereDynastyNames.Ming);
var reignTitle = Dynasties.Ming.GetReignTitle(MingReignTitles.Hongwu);

Console.WriteLine($"{dynasty.HistoriographicalDesignation}: {dynasty.StartYear}–{dynasty.EndYear}");
Console.WriteLine($"{reignTitle.Name}: {reignTitle.StartYear}–{reignTitle.EndYear}");
```

Reign titles can also be looked up by name, such as `Dynasties.Ming.GetReignTitle("hongwu")` or `Dynasties.TaySon.GetReignTitle("Cảnh Thịnh")`. Chinese names and pinyin are supported; Vietnamese dynasties also accept Vietnamese names with or without diacritics. Romanized names are case-insensitive. If a name is shared by multiple reign titles, use an enum value to select a specific one.

`TangReignTitles` contains 75 reign eras, including those of Wu Zhou. `WuZhouReignTitles` provides the 14-era subset from Tianshou through Shenlong, excluding Wu Zetian's earlier regency eras. `YuanReignTitles` runs from Zhongtong through Zhizheng; `NorthernYuanReignTitles` contains Zhizheng, Xuanguang, and Tianyuan. Shared eras have their full recorded ranges in both catalogs: Shenlong is 705–707, and Zhizheng is 1341–1370. Northern Yuan's later political continuation does not imply continuous reign-title coverage beyond Tianyuan.

Dynasty, period, and reign-title information provides `ToJson()`. The JSON contains `title` and `startYear`, and includes `endYear` when specified. Sinosphere dynasty and period records include localized names such as `title#zh` and `title#en`; `title` follows the current UI language. Sinosphere dynasty records also contain associated `periods` and, where supported, `reignTitles` arrays of JSON objects.

The repository also contains [Sinosphere JSON data](../assets/info/sinosphere.json), covering the Chinese, Korean, and Vietnamese records in the SDK. Its `periods` object groups keyed periods by scope; each dynasty's `period` array refers to them using `scope` and `key`. The `feudalState.zhou` array contains Zhou-era states keyed by the camel-case `ZhouFeudalStateNames` member; each record's `zhouPeriods` lists its Western Zhou, Spring and Autumn, and/or Warring States phases. The static file uses Chinese for the default `title` while retaining the available localized fields.

Selected European dynasties, including those of Russia, can also be looked up by enum value:

```csharp
var roman = RomanDynastyNames.JulioClaudian.GetDynasty();
var frankish = GermaniDynastyNames.Carolingian.GetDynasty();
var german = GermanDynastyNames.Hohenzollern.GetDynasty();
var british = BritishDynastyNames.Windsor.GetDynasty();
var french = FrenchDynastyNames.Valois.GetDynasty();
var iberian = IberianDynastyNames.Nasrid.GetDynasty();
var nordic = NordicDynastyNames.Bernadotte.GetDynasty();
var rus = RussianDynastyNames.Rurikid.GetDynasty();
Console.WriteLine($"{roman.HistoriographicalDesignation}: {roman.StartYear}–{roman.EndYear}");
```

These selected records contain localized historiographical names, including modern designations and descriptive translations. Year ranges may include interruptions; a continuing dynasty has a null `EndYear`. Some historical classifications and boundaries are approximate and provided for reference only.

The repository's [European dynasty JSON data](../assets/info/europe.json) groups these records under `britain`, `roman`, `germani`, `german`, `france`, `iberian`, `nordic`, and `russian`. Each record uses English for `title`, stores localized names as `title#<language>` and the Latin name as `titleLatin`, and omits `endYear` for a continuing dynasty. The file records dynasty names and dates; associated polities are available through the SDK.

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

Calendar ranges follow the full reign-title dates, not the dynasty's political boundaries. For example, Northern Yuan's Zhizheng year 28 is 1368 (its era began in 1341), and the Wu Zhou calendar includes the shared Shenlong era through 707.

## Dynasty enum values

`SinosphereDynastyNames` assigns explicit hexadecimal values to group dynasties and historical states. The higher digits generally indicate a major dynasty or period; lower digits distinguish phases, contemporary regimes, and related states. The grouping includes Korean and Vietnamese entries as well as Chinese dynasties and states.

- Major dynasties and periods generally use `0x1000` steps, such as Qin (`0x5000`), Western Han (`0x6000`), Tang (`0x9000`), Ming (`0xC000`), and Qing (`0xD000`). Within the `0xA000` group, the hundreds place distinguishes major regional regimes, such as Liao (`0xA200`), Goryeo (`0xA300`), Dali (`0xA400`), Northern Song (`0xA600`), and Southern Song (`0xA700`).
- Related regimes are grouped within broader periods. The Three Kingdoms use `0x7010`, `0x7020`, and `0x7030`; the Sixteen Kingdoms are grouped under `0x73xx`, and the Southern and Northern Dynasties under `0x74xx`. The Five Dynasties and Ten Kingdoms use `0xA0xx`, in the same wider group as the Liao, Song, Western Xia, and Jin states.
- Korean and Vietnamese states use distinct slots within the wider groups. For example, Goguryeo, Baekje, and Silla use `0x6510`–`0x6530`, while Ngo, Dinh, and Early Le use `0xA500`, `0xA510`, and `0xA520`; Ho and Later Tran use `0xC200` and `0xC210`.
- Northern Yuan (`0xBF00`) and Southern Ming (`0xCF00`) use the `0xXF00` slot to indicate their continuity with Yuan and Ming, respectively. Some late-dynasty rebel regimes use `0xXEXX` values, such as Han Song (`0xBE01`), Great Shun (`0xCE01`), and Great Xi (`0xCE02`); others use different slots, such as Zhang Chu (`0x5F01`). Later Jin (后金) uses `0xCFFF`; it is distinct from the Later Jin of the Five Dynasties (后晋, `0xA003`).

The values are identifiers, not a strict chronological ordering or a general encoding of political status. Grouping by period does not imply political subordination, and individual entries may be exceptions; use the declared enum members rather than deriving values from neighboring entries.

## Feudal/federal/city states

- Use `Dynasties.GetFeudalState` to look up an attested Zhou-era state.
- The `NineteenthCenturyGermanFederalStateNames` enum identifies historical member states from the German Confederation through the German Empire, including states later merged or annexed.
- The `AncientGreekCityStateNames` enum identifies selected ancient Greek city-states across the Mediterranean and Black Sea; it is not exhaustive.
