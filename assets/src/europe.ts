import data from '../../assets/info/europe.json';

export type EuropeRegion =
    | 'britain'
    | 'roman'
    | 'germani'
    | 'german'
    | 'france'
    | 'iberian'
    | 'nordic'
    | 'russian';

export interface EuropeDynasty {
    readonly title: string;
    readonly titleLatin: string;
    readonly startYear: number;
    readonly endYear?: number;

    readonly [key: `title#${string}`]: string | undefined;
}

export type EuropeData = Readonly<
    Record<EuropeRegion, readonly EuropeDynasty[]>
>;

export const europe: EuropeData = data;

export function getEuropeanDynasties(
    region: EuropeRegion,
): readonly EuropeDynasty[] {
    return europe[region];
}

export default europe;