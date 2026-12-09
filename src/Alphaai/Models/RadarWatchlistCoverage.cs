using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record RadarWatchlistCoverage
{
    [JsonPropertyName("no_recent_news")]
    public required IReadOnlyList<string> NoRecentNews
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("not_in_snapshot")]
    public required IReadOnlyList<string> NotInSnapshot
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RadarWatchlistCoverage? other)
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
