using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Violty.Globalization;

/// <summary>
/// Provides localized historical information about a European dynasty.
/// </summary>
/// <param name="english">The English designation.</param>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="startYear">The inclusive starting year; negative values represent BCE.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
public abstract class BaseEuropeDynastyInfo(string english, string latin, string greek, string french, string german, string italian, string russian, string chinese, int startYear, int? endYear) : BaseDynastyInfo
{
    /// <summary>
    /// Gets the historiographical designation in the current UI language.
    /// </summary>
    public override string HistoriographicalDesignation
    {
        get
        {
            var lang = (CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture).TwoLetterISOLanguageName;
            return lang switch
                {
                    "es" or "pt" or "az" or "bs" or "sr" or "uz" => HistoriographicalDesignationLatin,
                    "el" => HistoriographicalDesignationGreek,
                    "fr" => HistoriographicalDesignationFrench,
                    "de" => HistoriographicalDesignationGerman,
                    "it" => HistoriographicalDesignationItalian,
                    "zh" or "ja" or "ko" or "ii" or "bod" => HistoriographicalDesignationChinese,
                    "ru" or "mn" => HistoriographicalDesignationRussian,
                    _ => HistoriographicalDesignationEnglish,
                };
        }
    }

    /// <summary>
    /// Gets the Latin historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationLatin { get; } = latin;

    /// <summary>
    /// Gets the Greek historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationGreek { get; } = greek;

    /// <summary>
    /// Gets the English historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationEnglish { get; } = english;

    /// <summary>
    /// Gets the French historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationFrench { get; } = french;

    /// <summary>
    /// Gets the German historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationGerman { get; } = german;

    /// <summary>
    /// Gets the Italian historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationItalian { get; } = italian;

    /// <summary>
    /// Gets the Russian historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationRussian { get; } = russian;

    /// <summary>
    /// Gets the Chinese historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationChinese { get; } = chinese;

    /// <summary>
    /// Gets the starting year; negative values represent BCE.
    /// </summary>
    public override int StartYear { get; } = startYear;

    /// <summary>
    /// Gets the ending year, or <see langword="null"/> if the dynasty or state continues to the present.
    /// </summary>
    public override int? EndYear { get; } = endYear;
}

/// <summary>
/// Represents historical information about a Roman dynasty.
/// </summary>
/// <param name="english">The English designation.</param>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="startYear">The inclusive starting year; negative values represent BCE.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class RomanDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, int startYear, int? endYear, IReadOnlyList<RomanPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<RomanPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}

/// <summary>
/// Represents historical information about a Germanic dynasty.
/// </summary>
/// <param name="english">The English designation.</param>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="startYear">The inclusive starting year; negative values represent BCE.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class GermaniDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, int startYear, int? endYear, IReadOnlyList<GermaniPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<GermaniPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}

/// <summary>
/// Represents historical information about a German dynasty.
/// </summary>
/// <param name="english">The English designation.</param>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="startYear">The inclusive starting year; negative values represent BCE.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class GermanDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, int startYear, int? endYear, IReadOnlyList<GermanPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<GermanPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}

/// <summary>
/// Represents historical information about a British dynasty.
/// </summary>
/// <param name="english">The English designation.</param>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="irish">The Irish designation.</param>
/// <param name="welsh">The Welsh designation.</param>
/// <param name="startYear">The inclusive starting year; negative values represent BCE.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class BritishDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, string irish, string welsh, int startYear, int? endYear, IReadOnlyList<BritishPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the designation in the current UI language.
    /// </summary>
    public override string HistoriographicalDesignation => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
    {
        "ga" => HistoriographicalDesignationIrish,
        "cy" => HistoriographicalDesignationWelsh,
        _ => base.HistoriographicalDesignation,
    };

    /// <summary>
    /// Gets the Irish historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationIrish { get; } = irish;

    /// <summary>
    /// Gets the Welsh historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationWelsh { get; } = welsh;

    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<BritishPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}

/// <summary>
/// Represents historical information about a French dynasty.
/// </summary>
/// <param name="english">The English designation.</param>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="startYear">The inclusive starting year; negative values represent BCE.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class FrenchDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, int startYear, int? endYear, IReadOnlyList<FrenchPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<FrenchPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}

/// <summary>
/// Represents historical information about an Iberian dynasty.
/// </summary>
/// <param name="english">The English designation.</param>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="spanish">The Spanish designation.</param>
/// <param name="portuguese">The Portuguese designation.</param>
/// <param name="startYear">The inclusive starting year; negative values represent BCE.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class IberianDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, string spanish, string portuguese, int startYear, int? endYear, IReadOnlyList<IberianPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the designation in the current UI language.
    /// </summary>
    public override string HistoriographicalDesignation => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
    {
        "es" => HistoriographicalDesignationSpanish,
        "pt" => HistoriographicalDesignationPortuguese,
        _ => base.HistoriographicalDesignation,
    };

    /// <summary>
    /// Gets the Spanish historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationSpanish { get; } = spanish;

    /// <summary>
    /// Gets the Portuguese historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationPortuguese { get; } = portuguese;

    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<IberianPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}

/// <summary>
/// Represents historical information about a Nordic dynasty.
/// </summary>
/// <remarks>
/// Nordic-language designations are modern names or descriptive translations, not necessarily
/// names used by the dynasty. Norwegian Bokmål and Nynorsk are distinct written standards;
/// regional and minority languages are not represented by these national-language fields.
/// </remarks>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="english">The English designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="danish">The Danish designation.</param>
/// <param name="norwegianBokmal">The Norwegian Bokmål designation.</param>
/// <param name="norwegianNynorsk">The Norwegian Nynorsk designation.</param>
/// <param name="swedish">The Swedish designation.</param>
/// <param name="finnish">The Finnish designation.</param>
/// <param name="icelandic">The Icelandic designation.</param>
/// <param name="startYear">The inclusive starting year.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class NordicDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, string danish, string norwegianBokmal, string norwegianNynorsk, string swedish, string finnish, string icelandic, int startYear, int? endYear, IReadOnlyList<NordicPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the designation in the current UI language.
    /// </summary>
    public override string HistoriographicalDesignation => CultureInfo.CurrentUICulture.Name switch
    {
        var name when name.Equals("nn", StringComparison.OrdinalIgnoreCase) || name.StartsWith("nn-", StringComparison.OrdinalIgnoreCase) => HistoriographicalDesignationNorwegianNynorsk,
        _ => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
        {
            "da" => HistoriographicalDesignationDanish,
            "nb" or "no" => HistoriographicalDesignationNorwegianBokmal,
            "sv" => HistoriographicalDesignationSwedish,
            "fi" => HistoriographicalDesignationFinnish,
            "is" => HistoriographicalDesignationIcelandic,
            _ => base.HistoriographicalDesignation,
        },
    };

    /// <summary>
    /// Gets the Danish historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationDanish { get; } = danish;
    /// <summary>
    /// Gets the Norwegian Bokmål historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationNorwegianBokmal { get; } = norwegianBokmal;
    /// <summary>
    /// Gets the Norwegian Nynorsk historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationNorwegianNynorsk { get; } = norwegianNynorsk;
    /// <summary>
    /// Gets the Swedish historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationSwedish { get; } = swedish;
    /// <summary>
    /// Gets the Finnish historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationFinnish { get; } = finnish;
    /// <summary>
    /// Gets the Icelandic historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationIcelandic { get; } = icelandic;
    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<NordicPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}

/// <summary>
/// Represents historical information about a dynasty of Rus' or Russia.
/// </summary>
/// <remarks>
/// The designations are modern names or descriptive translations, not necessarily contemporary
/// names. Rus' is a shared historical heritage, not identical to the modern Russian state.
/// The language fields cover Russian, Ukrainian, Belarusian and Polish, not all regional or
/// minority official languages of the modern countries associated with these polities.
/// </remarks>
/// <param name="latin">The Latin designation.</param>
/// <param name="greek">The Greek designation.</param>
/// <param name="english">The English designation.</param>
/// <param name="french">The French designation.</param>
/// <param name="german">The German designation.</param>
/// <param name="italian">The Italian designation.</param>
/// <param name="russian">The Russian designation.</param>
/// <param name="chinese">The Chinese designation.</param>
/// <param name="ukrainian">The Ukrainian designation.</param>
/// <param name="belarusian">The Belarusian designation.</param>
/// <param name="polish">The Polish designation.</param>
/// <param name="startYear">The inclusive starting year.</param>
/// <param name="endYear">The inclusive ending year, or null for a continuing dynasty.</param>
/// <param name="polities">The associated polities; copied when the instance is created.</param>
public class RussianDynastyInfo(string latin, string greek, string english, string french, string german, string italian, string russian, string chinese, string ukrainian, string belarusian, string polish, int startYear, int? endYear, IReadOnlyList<RussianPolityNames> polities) : BaseEuropeDynastyInfo(english, latin, greek, french, german, italian, russian, chinese, startYear, endYear)
{
    /// <summary>
    /// Gets the designation in the current UI language.
    /// </summary>
    public override string HistoriographicalDesignation => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
    {
        "uk" => HistoriographicalDesignationUkrainian,
        "be" => HistoriographicalDesignationBelarusian,
        "pl" => HistoriographicalDesignationPolish,
        _ => base.HistoriographicalDesignation,
    };

    /// <summary>
    /// Gets the Ukrainian historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationUkrainian { get; } = ukrainian;

    /// <summary>
    /// Gets the Belarusian historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationBelarusian { get; } = belarusian;

    /// <summary>
    /// Gets the Polish historiographical designation.
    /// </summary>
    public string HistoriographicalDesignationPolish { get; } = polish;

    /// <summary>
    /// Gets the associated historical polities as a read-only snapshot.
    /// </summary>
    public IReadOnlyList<RussianPolityNames> Polities { get; } = Array.AsReadOnly((polities ?? throw new ArgumentNullException(nameof(polities))).ToArray());
}
