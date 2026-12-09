using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record TopStories2
{
    [JsonPropertyName("results")]
    [MaxLength(50)]
    public required IReadOnlyList<StoryCard> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the list was ranked.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// The ranking formula's version; a change to the formula increments it.
    /// </summary>
    [JsonPropertyName("ranking_version")]
    public required int RankingVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TopStories2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Results.ValueEquals(other.Results)
            && AsOf.ValueEquals(other.AsOf)
            && RankingVersion.ValueEquals(other.RankingVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Results);
        hash.AddValue(AsOf);
        hash.AddValue(RankingVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
