import data from './europe.json' with { type: 'json' };

/** Identifies a supported European historical region. */
export type IEuropeRegion =
    | 'britain'
    | 'roman'
    | 'germani'
    | 'german'
    | 'france'
    | 'iberian'
    | 'nordic'
    | 'russian';

/** Represents a European dynasty or ruling house. */
export interface IDynastyInfo {
    readonly title: string;
    readonly titleLatin: string;
    readonly startYear: number;
    readonly endYear?: number;

    readonly [key: `title#${string}`]: string | undefined;
}

/** Provides lookup operations for one European region. */
export interface IDynastySet {
    /** Lists all dynasties in the region. */
    list(): readonly IDynastyInfo[];
    /** Finds a dynasty by its default English title. */
    get(title: string): IDynastyInfo | undefined;
    /** Finds dynasties whose inclusive date range contains the specified year. */
    getByYear(year: number): readonly IDynastyInfo[];
}

/** Maps supported European regions to their dynasty catalogs. */
export type EuropeData = Readonly<
    Record<IEuropeRegion, readonly IDynastyInfo[]>
>;

function genDynastiesInfo(data: readonly IDynastyInfo[]): IDynastySet {
    return {
        list() {
            return data;
        },
        get(title: string) {
            if (!title) return undefined;
            return data.find(dynasty => dynasty.title === title);
        },
        getByYear(year: number) {
            return data.filter(dynasty =>
                dynasty.startYear <= year &&
                (dynasty.endYear === undefined || dynasty.endYear >= year)
            );
        },
    };
}

/** Dynasty catalog for Britain and England. */
export const britain = genDynastiesInfo(data.britain);
/** Dynasty catalog for Roman states. */
export const roman = genDynastiesInfo(data.roman);
/** Dynasty catalog for Germanic peoples and successor kingdoms. */
export const germani = genDynastiesInfo(data.germani);
/** Dynasty catalog for Germany. */
export const german = genDynastiesInfo(data.german);
/** Dynasty catalog for France. */
export const france = genDynastiesInfo(data.france);
/** Dynasty catalog for Iberian polities. */
export const iberian = genDynastiesInfo(data.iberian);
/** Dynasty catalog for the Nordic region. */
export const nordic = genDynastiesInfo(data.nordic);
/** Dynasty catalog for Rus' and Russia. */
export const russian = genDynastiesInfo(data.russian);

/**
 * Gets the dynasty catalog for a supported European region.
 * @param region The European region to query.
 * @returns The region catalog, or undefined when the region is missing or invalid.
 */
export function getEuropeanDynasties(
    region: IEuropeRegion,
): undefined | readonly IDynastyInfo[] {
    const dynasties = data[region];
    return dynasties?.length ? dynasties : undefined;
}
