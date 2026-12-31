# Static Dynasty Information

The `static` folder contains JSON datasets and TypeScript sources for accessing historical dynasty, state, period, and reign-title information.

## Contents

- [`info/`](./info/) contains the source data and TypeScript API files. See its [README](./info/README.md) for file and implementation details.
- `dist/` contains generated JavaScript, JSON, and declaration files produced by the TypeScript compiler; it is not tracked in the repository.
- [`images/`](./images/) contains static image assets used by the repository.

## JavaScript and TypeScript usage

The library uses ES modules and requires Node.js 24 or later. After installing the package, import its `dynasties/sinosphere` and `dynasties/europe` subpaths.

To build from the repository root, install the development dependencies and run:

```sh
npm install
npm run build
```

The following examples can be saved in an `.mjs` file and run with `node`. TypeScript users can also use the included declarations. Packaging runs the build automatically.

### Sinosphere

```js
import { dynasty, dynastyByYear, period, reignTitleByYear } from 'dynasties/sinosphere';

const tang = dynasty('唐'); // Look up the default Chinese title.
console.log(tang?.localeTitle('en')); // Tang
console.log(tang?.period()); // Associated historical periods
console.log(dynastyByYear(1368)); // Dynasties and states active in 1368
console.log(period({ scope: 'imperialChina', key: 'tang' }));
console.log(reignTitleByYear('明', 1368)); // Includes 洪武
```

`dynasties` lists all dynasty and state records, and `zhouFeudalState` lists Zhou-era feudal states. A dynasty object also provides `localeOfficialName(locale)`, `reignTitle(title)`, and `reignTitleByYear(year)`. The exported `reignTitle(dynastyTitle, title)` and `reignTitleByYear(dynastyTitle, year)` functions accept either a default dynasty title or a dynasty object.

Period scopes are `imperialChina`, `postImperialChina`, `korea`, and `vietnam`. Localized title and official-name lookups fall back to their default values when a translation is unavailable.

### Europe

```js
import { britain, getEuropeanDynasties } from 'dynasties/europe';

console.log(britain.get('House of Wessex')?.titleLatin); // Domus Westsaxonum
console.log(britain.getByYear(1066)); // Houses active in 1066
console.log(britain.list()); // All British records
console.log(getEuropeanDynasties('roman')); // Roman records
```

The region catalogs are `britain`, `roman`, `germani`, `german`, `france`, `iberian`, `nordic`, and `russian`; each provides `list()`, `get(title)`, and `getByYear(year)`. Titles passed to `get` must match the default English title exactly. Localized titles are available on records through fields such as `record['title#zh']`.

Single-record lookups return `undefined` when no match exists; year lookups return an array, which may be empty. Date ranges include both endpoints.

## Data conventions

Dynasties and states use year ranges with integer year precision. Negative years represent BCE, and an omitted `endYear` represents an open-ended range.

Localized names are stored in fields such as `title#zh` and `title#en`. The corresponding `title` field is the default name. Sinosphere records may associate one or more periods through `scope` and `key` references.
