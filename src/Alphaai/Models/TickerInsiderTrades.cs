using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record TickerInsiderTrades
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Earliest recorded transaction date for this ticker; charts should not claim history from before it. <c>null</c> when nothing is recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_start")]
    public DateTimeOffset? CoverageStart { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public JsonElement? Summary { get; init; }

    /// <summary>
    /// Calendar-month buckets, zero-filled up to the current month and capped to the trailing 12 months. First page only; <c>null</c> on cursor pages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("series")]
    public IReadOnlyList<InsiderTradesMonthBucket>? Series { get; init; }

    /// <summary>
    /// ISO-week buckets keyed by their Monday, zero-filled up to the current week over the same 12-month horizon. First page only; <c>null</c> on cursor pages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("series_weekly")]
    public IReadOnlyList<InsiderTradesWeekBucket>? SeriesWeekly { get; init; }

    /// <summary>
    /// Every event of the trailing 12 months, both sides, independent of the paginated list below — a chart never shows a bar without its marks. First page only; <c>null</c> on cursor pages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chart_events")]
    public IReadOnlyList<InsiderTradeEvent>? ChartEvents { get; init; }

    /// <summary>
    /// One page of the event history, newest first; honors <c>side</c>.
    /// </summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<InsiderTradeEvent> Events
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Opaque cursor for the next (older) page; <c>null</c> at the end of the recorded history.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TickerInsiderTrades? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && CoverageStart.ValueEquals(other.CoverageStart)
            && Summary.ValueEquals(other.Summary)
            && Series.ValueEquals(other.Series)
            && SeriesWeekly.ValueEquals(other.SeriesWeekly)
            && ChartEvents.ValueEquals(other.ChartEvents)
            && Events.ValueEquals(other.Events)
            && NextCursor.ValueEquals(other.NextCursor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(CoverageStart);
        hash.AddValue(Summary);
        hash.AddValue(Series);
        hash.AddValue(SeriesWeekly);
        hash.AddValue(ChartEvents);
        hash.AddValue(Events);
        hash.AddValue(NextCursor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
