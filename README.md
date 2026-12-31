# Dynasties

Historical information about dynasties, states, reign titles, and periods across the Sinosphere and selected parts of Europe. The repository contains a .NET library and command-line interface, a JavaScript and TypeScript library, and JSON datasets.

## Historical scope

The Sinosphere catalog covers Chinese, Korean, and Vietnamese dynasties and states, historical periods, supported reign titles, and selected Zhou-era feudal states. The European catalog covers selected dynasties of Rome, the Germanic peoples, Germany, Britain, France, Iberia, the Nordic region, and Rus' and Russia.

Dates follow commonly used historical chronologies and may vary between sources. Year ranges have year precision, can include interruptions or overlaps, and use negative numbers for BCE. Period associations provide chronological context and do not necessarily imply political subordination. The catalogs are selective, and localized names may be modern designations or descriptive translations.

## C# projects

- [Sdk](Sdk/README.md) provides the .NET dynasty and state information library and a command-line interface. It supports dynasty lookup, localized names, historical periods, reign titles, a Gregorian reign-title calendar, and selected feudal, federal, and city-state information.
- [UnitTests](UnitTests/UnitTests.csproj) contains the MSTest tests for the C# implementation and repository data.

The solution is [Dynasties.slnx](Dynasties.slnx); both projects target .NET 10. See the [C# project README](Sdk/README.md) for API examples and details.

## JavaScript and TypeScript

The [static](static/README.md) directory provides an ES module library for accessing the datasets. It requires Node.js 24 or later and exposes the `dynasties/sinosphere` and `dynasties/europe` package subpaths. See the [static README](static/README.md) for build instructions and usage examples; the npm package configuration is in [package.json](package.json).

## JSON datasets

The datasets can also be used independently of the libraries and follow the historical information in the C# project:

- [Sinosphere](static/info/sinosphere.json): `periods` groups keyed periods by scope; dynasty `period` arrays reference them by `scope` and `key`. The `feudalState.zhou` array contains Zhou-era states keyed by the camel-case `ZhouFeudalStateNames` member; `zhouPeriods` records the Western Zhou, Spring and Autumn, and/or Warring States phases. The default `title` is Chinese, with available localized fields alongside it.
- [Europe](static/info/europe.json): records are grouped under `britain`, `roman`, `germani`, `german`, `france`, `iberian`, `nordic`, and `russian`. The default `title` is English, localized names use `title#<language>`, and the Latin name uses `titleLatin`. Continuing dynasties omit `endYear`. Associated polities are available through the C# project.

The Sinosphere data includes reign-title lists where available; shared reign titles retain their complete recorded ranges. For example, Shenlong appears in both Tang and Wu Zhou records for 705–707, and Zhizheng appears in both Yuan and Northern Yuan records for 1341–1370.

See the [data and implementation README](static/info/README.md) for details about the JSON files and TypeScript sources.
