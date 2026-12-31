import data from './sinosphere.json' with { type: 'json' };

export type IPeriodScope =
    | 'imperialChina'
    | 'postImperialChina'
    | 'korea'
    | 'vietnam';

/** Represents a reign title and its inclusive historical year range. */
export interface IReignTitle {
    readonly title: string;
    readonly startYear: number;
    readonly endYear?: number;
}

/** Represents a historical period within a specific Sinosphere region. */
export interface IPeriod {
    readonly key: string;
    readonly title: string;
    readonly startYear: number;
    readonly endYear?: number;

    readonly [key: `title#${string}`]: string | undefined;
}

/** References a historical period by its scope and unique key. */
export interface IPeriodReference {
    readonly scope: IPeriodScope;
    readonly key: string;
}

interface IDynastyRawData {
    readonly title: string;
    readonly startYear: number;
    readonly endYear?: number;
    readonly officialName?: string;
    readonly period: readonly IPeriodReference[];
    readonly reignTitles?: readonly IReignTitle[];

    readonly [key: `title#${string}`]: string | undefined;
    readonly [key: `officialName#${string}`]: string | undefined;
}

/** Provides localized names, date ranges, periods, and reign titles for a dynasty or state. */
export interface IDynastyInfo {
    readonly title: string;
    readonly startYear: number;
    readonly endYear?: number;
    readonly officialName?: string;
    readonly reignTitles: undefined | readonly IReignTitle[];

    /** Gets the localized dynasty title, falling back to the default title. */
    localeTitle(locale: string): string | undefined;
    /** Gets the localized official name, falling back to the default official name. */
    localeOfficialName(locale: string): string | undefined;
    /** Gets the historical periods associated with the dynasty or state. */
    period(): readonly IPeriod[];
    /** Gets a reign title by its exact title. */
    reignTitle(title: string): IReignTitle | undefined;
    /** Gets reign titles that include the specified year. */
    reignTitleByYear(year: number): IReignTitle[];
}

/** Represents a Zhou-era feudal state. */
export interface IZhouFeudalState {
    readonly key: string;
    readonly title: string;
    readonly startYear: number;
    readonly endYear: number;
    readonly officialName?: string;
    readonly zhouPeriods: readonly string[];

    readonly [key: `title#${string}`]: string | undefined;
}

function getDynastyInfo(data: IDynastyRawData): IDynastyInfo {
    const periods = data.period
        .map(reference => period(reference))
        .filter((item): item is IPeriod => item !== undefined);
    return {
        title: data.title,
        startYear: data.startYear,
        endYear: data.endYear,
        officialName: data.officialName,
        reignTitles: data.reignTitles,
        period() {
            return periods;
        },
        localeTitle(locale: string) {
            return data[`title#${locale}`] ?? data.title;
        },
        localeOfficialName(locale: string) {
            return data[`officialName#${locale}`] ?? data.officialName;
        },
        reignTitle(title: string) {
            return data.reignTitles?.find(reignTitle => reignTitle.title === title);
        },
        reignTitleByYear(year: number) {
            return data.reignTitles?.filter(reignTitle =>
                reignTitle.startYear <= year &&
                (reignTitle.endYear === undefined || reignTitle.endYear >= year)
            ) ?? [];
        }
    };
}

/** The complete catalog of Sinosphere dynasties and states. */
export const dynasties = (data.dynasties as IDynastyRawData[]).map(ele => getDynastyInfo(ele));

/** Zhou-era feudal states. */
export const zhouFeudalState = data.feudalState.zhou as IZhouFeudalState[];

/**
 * Resolves a period reference to the corresponding period data.
 * @param reference The scope and key identifying the period.
 * @returns The matching period, or undefined when the reference is invalid or missing.
 */
export function period(
    reference: IPeriodReference,
): IPeriod | undefined {
    if (!reference?.key || !reference.scope) return undefined;
    return data.periods[reference.scope]?.find(period => period.key === reference.key);
}

/**
 * Finds a dynasty or state by its default title.
 * @param title The default Chinese title used by the dataset.
 * @returns The matching dynasty or state, or undefined when no match exists.
 */
export function dynasty(
    title: string,
): IDynastyInfo | undefined {
    if (!title) return undefined;
    return dynasties.find(dynasty => dynasty.title === title);
}

/**
 * Gets all dynasties and states active during the specified year.
 * @param year The year to query.
 * @returns Dynasties and states whose inclusive date ranges contain the year.
 */
export function dynastyByYear(
    year: number,
): IDynastyInfo[] {
    return dynasties.filter(dynasty =>
        dynasty.startYear <= year &&
        (dynasty.endYear === undefined || dynasty.endYear >= year)
    );
}

/**
 * Finds a reign title belonging to a dynasty or state.
 * @param dynastyTitle A dynasty title or dynasty information object.
 * @param title The exact reign-title text.
 * @returns The matching reign title, or undefined when no match exists.
 */
export function reignTitle(
    dynastyTitle: string | IDynastyInfo,
    title: string,
): IReignTitle | undefined {
    if (!dynastyTitle) return undefined;
    const item = typeof dynastyTitle === 'string' ? dynasty(dynastyTitle) : dynastyTitle;
    return item?.reignTitle(title);
}

/**
 * Gets reign titles belonging to a dynasty or state that include the specified year.
 * @param dynastyTitle A dynasty title or dynasty information object.
 * @param year The year to query.
 * @returns Reign titles whose inclusive date ranges contain the year.
 */
export function reignTitleByYear(
    dynastyTitle: string | IDynastyInfo,
    year: number,
): IReignTitle[] {
    if (!dynastyTitle) return [];
    const item = typeof dynastyTitle === 'string' ? dynasty(dynastyTitle) : dynastyTitle;
    return item?.reignTitleByYear(year) ?? [];
}
