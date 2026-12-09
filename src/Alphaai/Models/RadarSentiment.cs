using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record RadarSentiment
{
    [JsonPropertyName("value")]
    public required double Value { get; init; }

    [JsonPropertyName("usable_stories")]
    public required int UsableStories { get; init; }

    [JsonPropertyName("coverage")]
    public required double Coverage { get; init; }

    [JsonPropertyName("reason")]
    public required string Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
