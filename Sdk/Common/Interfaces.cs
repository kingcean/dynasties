using System;
using System.Collections.Generic;
using System.Text;
using Trivial.Data;

namespace Violty.Globalization;

/// <summary>
/// Defines the common year range with name.
/// </summary>
internal interface INamedYearsPeriodInfo : INamePropertyModel
{
    /// <summary>
    /// Gets the starting year; negative values represent BCE.
    /// </summary>
    public int StartYear { get; }

    /// <summary>
    /// Gets the ending year, or <see langword="null"/> if it continues to the present.
    /// </summary>
    public int? EndYear { get; }
}
