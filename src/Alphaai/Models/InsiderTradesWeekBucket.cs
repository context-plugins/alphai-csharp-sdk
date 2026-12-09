using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record InsiderTradesWeekBucket
{
    /// <summary>
    /// Monday of the ISO week.
    /// </summary>
    [JsonPropertyName("week_start")]
    public required DateTimeOffset WeekStart { get; init; }

    [JsonPropertyName("buy_count")]
    public required int BuyCount { get; init; }

    [JsonPropertyName("sell_count")]
    public required int SellCount { get; init; }

    [JsonPropertyName("buy_value_usd")]
    public required string BuyValueUsd
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sell_value_usd")]
    public required string SellValueUsd
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
