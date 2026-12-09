using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record WatchlistCoverage
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("no_recent_news")]
    public IReadOnlyList<string>? NoRecentNews { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("not_in_snapshot")]
    public IReadOnlyList<string>? NotInSnapshot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WatchlistCoverage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NoRecentNews.ValueEquals(other.NoRecentNews)
            && NotInSnapshot.ValueEquals(other.NotInSnapshot)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NoRecentNews);
        hash.AddValue(NotInSnapshot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
