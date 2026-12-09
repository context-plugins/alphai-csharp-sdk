using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record NewsContextEnhancement
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("background_context")]
    public string? BackgroundContext { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("impact_analysis")]
    public string? ImpactAnalysis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key_entities")]
    public IReadOnlyList<KeyEntity>? KeyEntities { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_relevance_summary")]
    public string? MarketRelevanceSummary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimated_read_time_minutes")]
    public int? EstimatedReadTimeMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NewsContextEnhancement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BackgroundContext.ValueEquals(other.BackgroundContext)
            && ImpactAnalysis.ValueEquals(other.ImpactAnalysis)
            && KeyEntities.ValueEquals(other.KeyEntities)
            && MarketRelevanceSummary.ValueEquals(other.MarketRelevanceSummary)
            && EstimatedReadTimeMinutes.ValueEquals(other.EstimatedReadTimeMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BackgroundContext);
        hash.AddValue(ImpactAnalysis);
        hash.AddValue(KeyEntities);
        hash.AddValue(MarketRelevanceSummary);
        hash.AddValue(EstimatedReadTimeMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
