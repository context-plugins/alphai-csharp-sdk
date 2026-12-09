using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record WatchlistBriefDto
{
    [JsonPropertyName("generated_at")]
    public required DateTimeOffset GeneratedAt { get; init; }

    [JsonPropertyName("window_start")]
    public required DateTimeOffset WindowStart { get; init; }

    [JsonPropertyName("window_end")]
    public required DateTimeOffset WindowEnd { get; init; }

    [JsonPropertyName("hours")]
    public required int Hours { get; init; }

    [JsonPropertyName("tickers")]
    public required IReadOnlyList<string> Tickers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("unknown_tickers")]
    public required IReadOnlyList<string> UnknownTickers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("events")]
    public required IReadOnlyList<BriefEventDto> Events
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("filings")]
    public required IReadOnlyList<BriefEventDto> Filings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("upcoming_earnings")]
    public required IReadOnlyList<BriefEarningsDateDto> UpcomingEarnings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events_truncated")]
    public bool? EventsTruncated { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filings_truncated")]
    public bool? FilingsTruncated { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WatchlistBriefDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GeneratedAt.ValueEquals(other.GeneratedAt)
            && WindowStart.ValueEquals(other.WindowStart)
            && WindowEnd.ValueEquals(other.WindowEnd)
            && Hours.ValueEquals(other.Hours)
            && Tickers.ValueEquals(other.Tickers)
            && UnknownTickers.ValueEquals(other.UnknownTickers)
            && Events.ValueEquals(other.Events)
            && Filings.ValueEquals(other.Filings)
            && UpcomingEarnings.ValueEquals(other.UpcomingEarnings)
            && EventsTruncated.ValueEquals(other.EventsTruncated)
            && FilingsTruncated.ValueEquals(other.FilingsTruncated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GeneratedAt);
        hash.AddValue(WindowStart);
        hash.AddValue(WindowEnd);
        hash.AddValue(Hours);
        hash.AddValue(Tickers);
        hash.AddValue(UnknownTickers);
        hash.AddValue(Events);
        hash.AddValue(Filings);
        hash.AddValue(UpcomingEarnings);
        hash.AddValue(EventsTruncated);
        hash.AddValue(FilingsTruncated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
