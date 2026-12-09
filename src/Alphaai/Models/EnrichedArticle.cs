using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Core.Validation.Attributes;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record EnrichedArticle
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public NewsCategory? Category { get; init; }

    /// <summary>
    /// Validated tickers the article mentions — only symbols present in <c>/api/symbols/</c> survive enrichment-time verification against the article text. Mirrors <c>ai_trading_insights.ticker_analysis[].ticker</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tickers")]
    public IReadOnlyList<string>? Tickers { get; init; }

    /// <summary>
    /// How much trading value the article itself carries (rates the
    /// article, not the company; deterministic — same article, same
    /// score):
    /// 1–2 no trading relevance · 3–4 derivative content about
    /// already-known events · 5–6 macro/sector datapoints, minor-but-real
    /// company news · 7–8 real company news with a fresh catalyst ·
    /// 9–10 primary, material, newly disclosed.
    /// SEC Form 4 rows are scored from the transaction itself (size,
    /// buy vs. sell, 10b5-1 plan or not) rather than by the model; a
    /// sale tops out at 6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relevance_score")]
    [Minimum(1)]
    [Maximum(10)]
    public int? RelevanceScore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ai_trading_insights")]
    public AiTradingInsights? AiTradingInsights { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("news_context_enhancement")]
    public NewsContextEnhancement? NewsContextEnhancement { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnrichedArticle? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Category.ValueEquals(other.Category)
            && Tickers.ValueEquals(other.Tickers)
            && RelevanceScore.ValueEquals(other.RelevanceScore)
            && AiTradingInsights.ValueEquals(other.AiTradingInsights)
            && NewsContextEnhancement.ValueEquals(other.NewsContextEnhancement)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Category);
        hash.AddValue(Tickers);
        hash.AddValue(RelevanceScore);
        hash.AddValue(AiTradingInsights);
        hash.AddValue(NewsContextEnhancement);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
