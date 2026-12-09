using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record AiTradingInsights
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ticker_analysis")]
    public IReadOnlyList<TickerAnalysis>? TickerAnalysis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("news_trading_value")]
    public NewsTradingValue? NewsTradingValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indirect_market_effects")]
    public IndirectMarketEffects? IndirectMarketEffects { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternative_perspectives")]
    public AlternativePerspectives? AlternativePerspectives { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AiTradingInsights? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TickerAnalysis.ValueEquals(other.TickerAnalysis)
            && NewsTradingValue.ValueEquals(other.NewsTradingValue)
            && IndirectMarketEffects.ValueEquals(other.IndirectMarketEffects)
            && AlternativePerspectives.ValueEquals(other.AlternativePerspectives)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TickerAnalysis);
        hash.AddValue(NewsTradingValue);
        hash.AddValue(IndirectMarketEffects);
        hash.AddValue(AlternativePerspectives);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
