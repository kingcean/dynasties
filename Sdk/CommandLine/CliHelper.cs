using System;
using System.Collections.Generic;
using System.Text;
using Trivial.CommandLine;
using Violty.Globalization;

namespace Violty.CommandLine;

public static class DynastyCliHelper
{
    public static void WriteLine(this StyleConsole? console, BaseDynastyInfo dynasty)
    {
        console ??= StyleConsole.Default;
        console.Write(dynasty.HistoriographicalDesignation);
        console.Write(" \t");
        if (dynasty.StartYear < 0)
        {
            if (!dynasty.EndYear.HasValue) console.WriteLine($"{-dynasty.StartYear} BCE - present");
            else if (dynasty.EndYear.Value < 0) console.WriteLine($"{-dynasty.StartYear} - {-dynasty.EndYear.Value} BCE");
            else console.WriteLine($"{-dynasty.StartYear} BCE - {dynasty.EndYear}");
        }
        else
        {
            if (!dynasty.EndYear.HasValue) console.WriteLine($"{dynasty.StartYear} BC - present");
            else console.WriteLine($"{dynasty.StartYear} - {Math.Abs(dynasty.EndYear.Value)} BC");
        }
    }

    public static void WriteLine(this StyleConsole? console, IEnumerable<BaseDynastyInfo> dynasties)
    {
        console ??= StyleConsole.Default;
        foreach (var dynasty in dynasties)
        {
            console.Write(ConsoleColor.Blue, "· ");
            WriteLine(console, dynasty);
        }
    }

    public static void WriteLine<T>(this StyleConsole? console, Func<T, BaseDynastyInfo> dynastyInfoMaker)
        where T : struct, Enum
    {
        console ??= StyleConsole.Default;
        var enums = Enum.GetValues<T>();
        foreach (var item in enums)
        {
            try
            {
                var dynasty = dynastyInfoMaker(item);
                if (dynasty is null) continue;
                console.Write(ConsoleColor.Blue, "· ");
                WriteLine(console, dynasty);
            }
            catch (NotSupportedException)
            {
            }
            catch (ArgumentException)
            {
            }
        }
    }
}
