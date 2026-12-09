using System;
using Alphaai.Models.Enums;

namespace Alphaai.Requests.Calendar;

/// <summary>
/// The inputs of the GetApiCalendarEarnings operation.
/// </summary>
public sealed record GetApiCalendarEarningsRequest
{
    /// <summary>
    /// First market day, inclusive, <c>YYYY-MM-DD</c>. Default: today in New York. Days more than 7 days before today hold no rows.
    /// </summary>
    public DateTimeOffset? FromDate { get; init; }

    /// <summary>
    /// Last market day, exclusive. Default <c>from_date</c> + 7 days; span capped at 45 days.
    /// </summary>
    public DateTimeOffset? ToDate { get; init; }

    /// <summary>
    /// Only these companies, comma-separated, up to 50. Another share class of a company matches and answers under the symbol you asked for.
    /// </summary>
    public string? Ticker { get; init; }

    /// <summary>
    /// Only this sector, case-insensitive, as <c>/api/symbols/</c> spells it.
    /// </summary>
    public string? Sector { get; init; }

    /// <summary>
    /// <c>full</c> adds <c>previous_read</c> and <c>report_read</c> to each row.
    /// </summary>
    public DetailGetApiCalendarEarnings? Detail { get; init; }
}
