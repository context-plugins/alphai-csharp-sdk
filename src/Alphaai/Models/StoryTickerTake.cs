using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record StoryTickerTake
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("impact")]
    public required Sentiment Impact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One line on why.
    /// </summary>
    [JsonPropertyName("note")]
    public required string Note
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
