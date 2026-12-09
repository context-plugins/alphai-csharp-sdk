using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record Coverage
{
    /// <summary>
    /// When the cached payload was assembled (UTC).
    /// </summary>
    [JsonPropertyName("generated_at")]
    public required DateTimeOffset GeneratedAt { get; init; }

    /// <summary>
    /// The instant the counts were taken (UTC). Up to a day older than the response — the passport is recomputed daily, not per request.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// Always <c>true</c>. Research information, not investment advice.
    /// </summary>
    [JsonPropertyName("research_only")]
    public required bool ResearchOnly { get; init; }

    /// <summary>
    /// Fixed order: publisher_news, sec_form4, sec_form8k, sec_form6k, earnings_reads, earnings_schedule, economic_calendar. A source with no rows is still present, with null dates and <c>rows_total: 0</c>.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<CoverageSource> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Coverage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GeneratedAt.ValueEquals(other.GeneratedAt)
            && AsOf.ValueEquals(other.AsOf)
            && ResearchOnly.ValueEquals(other.ResearchOnly)
            && Sources.ValueEquals(other.Sources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GeneratedAt);
        hash.AddValue(AsOf);
        hash.AddValue(ResearchOnly);
        hash.AddValue(Sources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
