# Dynasty Data and Implementation

This directory contains the JSON datasets and TypeScript sources for the Sinosphere and European catalogs. For usage examples, see the [static README](../README.md).

## Files

- [`sinosphere.json`](./sinosphere.json) contains Chinese, Korean, and Vietnamese dynasty and state information, historical periods, reign titles, and Zhou-era feudal states.
- [`sinosphere.ts`](./sinosphere.ts) provides typed accessors for the Sinosphere JSON data.
- [`europe.json`](./europe.json) contains selected dynasty and ruling-house information for Britain, Rome, the Germanic peoples, Germany, France, Iberia, the Nordic region, and Russia.
- [`europe.ts`](./europe.ts) provides typed lookup helpers for the European JSON data.
- [`tsconfig.json`](./tsconfig.json) configures the TypeScript build.

## Data and lookup implementation

Both modules import their corresponding JSON files. Names use `title` as the default and `title#<locale>` for available translations. The Sinosphere dataset uses Chinese default titles; the European dataset uses English default titles and includes `titleLatin`.

In the Sinosphere dataset, `periods` groups periods by scope and each dynasty's `period` array references periods by scope and key. The TypeScript module resolves these references when it constructs dynasty objects; unresolved references are omitted. Optional reign-title lists and localized official names come from the dynasty records. Zhou feudal states are stored under `feudalState.zhou`.

The European dataset groups records by region. The TypeScript module wraps each region's array in lookup methods and exposes the arrays through `getEuropeanDynasties`.

Both modules use inclusive year ranges and treat a missing `endYear` as open-ended. Name lookups match the default title exactly.

## Build output

The TypeScript configuration uses `NodeNext` module resolution, imports JSON modules, and generates JavaScript, declarations, and source maps in `../dist`. Run `npm run build` from the repository root to compile the sources.
