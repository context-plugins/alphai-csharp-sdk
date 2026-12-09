using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record RadarSignalAccess
{
    [JsonPropertyName("tier")]
    public required Tier Tier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("delay_seconds")]
    public required int DelaySeconds { get; init; }

    [JsonPropertyName("scope")]
    public required Scope Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("watchlist_count")]
    public required int WatchlistCount { get; init; }

    [JsonPropertyName("watchlist_limit")]
    public required int WatchlistLimit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
