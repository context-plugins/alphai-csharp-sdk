using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record TickerSentimentSummary
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("days")]
    public required int Days { get; init; }

    /// <summary>
    /// Articles with a sentiment call in the window — the sum of the <c>daily</c> buckets.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    [JsonPropertyName("bullish")]
    public required int Bullish { get; init; }

    [JsonPropertyName("neutral")]
    public required int Neutral { get; init; }

    [JsonPropertyName("bearish")]
    public required int Bearish { get; init; }

    [JsonPropertyName("daily")]
    public required IReadOnlyList<DailySentimentBucket> Daily
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TickerSentimentSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Days.ValueEquals(other.Days)
            && Total.ValueEquals(other.Total)
            && Bullish.ValueEquals(other.Bullish)
            && Neutral.ValueEquals(other.Neutral)
            && Bearish.ValueEquals(other.Bearish)
            && Daily.ValueEquals(other.Daily)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Days);
        hash.AddValue(Total);
        hash.AddValue(Bullish);
        hash.AddValue(Neutral);
        hash.AddValue(Bearish);
        hash.AddValue(Daily);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
