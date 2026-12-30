import data from '../../assets/info/sinosphere.json';

export type PeriodScope =
    | 'imperialChina'
    | 'postImperialChina'
    | 'korea'
    | 'vietnam';

export interface ReignTitle {
    readonly title: string;
    readonly startYear: number;
    readonly endYear?: number;
}

export interface Period {
    readonly key: string;
    readonly title: string;
    readonly startYear: number;
    readonly endYear?: number;

    readonly [key: `title#${string}`]: string | undefined;
}

export interface PeriodReference {
    readonly scope: PeriodScope;
    readonly key: string;
}

export interface SinosphereDynasty {
    readonly title: string;
    readonly startYear: number;
    readonly endYear?: number;
    readonly officialName?: string;
    readonly period: readonly PeriodReference[];
    readonly reignTitles?: readonly ReignTitle[];

    readonly [key: `title#${string}`]: string | undefined;
    readonly [key: `officialName#${string}`]: string | undefined;
}

export interface SinosphereData {
    readonly periods: Readonly<
        Record<PeriodScope, readonly Period[]>
    >;
    readonly dynasties: readonly SinosphereDynasty[];
}

export const sinosphere = data as SinosphereData;

export function getPeriod(
    reference: PeriodReference,
): Period | undefined {
    return sinosphere.periods[reference.scope]
        .find(period => period.key === reference.key);
}

export default sinosphere;