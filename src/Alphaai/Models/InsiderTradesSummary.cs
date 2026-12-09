using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record InsiderTradesSummary
{
    [JsonPropertyName("last_3m")]
    public required Last3M Last3M
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("last_12m")]
    public required Last12M Last12M
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("all_time")]
    public required AllTime AllTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Most active reporters of the last 12 months, at most five.
    /// </summary>
    [JsonPropertyName("top_insiders")]
    public required IReadOnlyList<InsiderTradesTopInsider> TopInsiders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InsiderTradesSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Last3M.ValueEquals(other.Last3M)
            && Last12M.ValueEquals(other.Last12M)
            && AllTime.ValueEquals(other.AllTime)
            && TopInsiders.ValueEquals(other.TopInsiders)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Last3M);
        hash.AddValue(Last12M);
        hash.AddValue(AllTime);
        hash.AddValue(TopInsiders);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
