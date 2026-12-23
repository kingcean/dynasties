using System.Drawing;
using Trivial.Collection;
using Trivial.CommandLine;
using Violty.CommandLine;
using Violty.Globalization;

var console = StyleConsole.Default;
console.WriteLine(new LinearGradientConsoleStyle(ConsoleColor.DarkBlue, Color.FromArgb(0, 0x6F, 0x32, 0xF5), Color.FromArgb(0, 0xC7, 0x25, 0xB9)), "Dynasties");
console.WriteLine();
var arguments = new CommandArguments(args);
var selected = arguments.GetFirstOrNext("dynasties")?.Value;
if (string.IsNullOrWhiteSpace(selected))
{
    var selection = new SelectionData<string>
    {
        { "Sinosphere", "sinosphere" },
        { "Roman", "roman" },
        { "Germani", "germani" },
        { "German", "german" },
        { "British", "british" },
        { "French", "french" },
        { "Nordic", "nordic" },
        { "Iberian", "iberian" }
    };
    console.WriteLine("Select a dynasty group:");
    var info = console.Select(selection, new()
    {
        Question = null,
        Prefix = "· ",
        SelectedPrefix = "√ "
    });
    selected = info.Data ?? info.Value ?? string.Empty;
}

switch (selected.Trim().ToLowerInvariant())
{
    case "sinosphere":
    case "chinese":
    case "china":
        DynastyCliHelper.WriteLine<SinosphereDynastyNames>(console, Dynasties.GetDynasty);
        break;
    case "roman":
    case "rome":
        DynastyCliHelper.WriteLine<RomanDynastyNames>(console, Dynasties.GetDynasty);
        break;
    case "germani":
        DynastyCliHelper.WriteLine<GermanDynastyNames>(console, Dynasties.GetDynasty);
        break;
    case "german":
    case "germany":
        DynastyCliHelper.WriteLine<GermanDynastyNames>(console, Dynasties.GetDynasty);
        break;
    case "british":
    case "britain":
        DynastyCliHelper.WriteLine<BritishDynastyNames>(console, Dynasties.GetDynasty);
        break;
    case "french":
    case "france":
        DynastyCliHelper.WriteLine<FrenchDynastyNames>(console, Dynasties.GetDynasty);
        break;
    case "nordic":
    case "scandinavia":
    case "viking":
        DynastyCliHelper.WriteLine<NordicDynastyNames>(console, Dynasties.GetDynasty);
        break;
    case "iberian":
    case "iberia":
        DynastyCliHelper.WriteLine<IberianDynastyNames>(console, Dynasties.GetDynasty);
        break;
    default:
        console.WriteLine(ConsoleColor.Yellow, "Not supported command.");
        break;
}
