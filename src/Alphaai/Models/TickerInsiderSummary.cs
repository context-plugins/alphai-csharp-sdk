using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Core.Validation.Attributes;

namespace Alphaai.Models;

public record TickerInsiderSummary
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("days")]
    public required int Days { get; init; }

    [JsonPropertyName("total_transactions")]
    public required int TotalTransactions { get; init; }

    [JsonPropertyName("buy_count")]
    public required int BuyCount { get; init; }

    [JsonPropertyName("sell_count")]
    public required int SellCount { get; init; }

    /// <summary>
    /// Decimal string in USD; null when the window has no buys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buy_value_usd")]
    public string? BuyValueUsd { get; init; }

    /// <summary>
    /// Decimal string in USD; null when the window has no sells.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sell_value_usd")]
    public string? SellValueUsd { get; init; }

    /// <summary>
    /// Share of transactions executed under a pre-arranged 10b5-1 plan, in percent.
    /// </summary>
    [JsonPropertyName("pct_10b5_1")]
    [Minimum(0)]
    [Maximum(100)]
    public required int Pct10B51 { get; init; }

    [JsonPropertyName("top_insiders")]
    public required IReadOnlyList<TopInsider> TopInsiders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TickerInsiderSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Days.ValueEquals(other.Days)
            && TotalTransactions.ValueEquals(other.TotalTransactions)
            && BuyCount.ValueEquals(other.BuyCount)
            && SellCount.ValueEquals(other.SellCount)
            && BuyValueUsd.ValueEquals(other.BuyValueUsd)
            && SellValueUsd.ValueEquals(other.SellValueUsd)
            && Pct10B51.ValueEquals(other.Pct10B51)
            && TopInsiders.ValueEquals(other.TopInsiders)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Days);
        hash.AddValue(TotalTransactions);
        hash.AddValue(BuyCount);
        hash.AddValue(SellCount);
        hash.AddValue(BuyValueUsd);
        hash.AddValue(SellValueUsd);
        hash.AddValue(Pct10B51);
        hash.AddValue(TopInsiders);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
