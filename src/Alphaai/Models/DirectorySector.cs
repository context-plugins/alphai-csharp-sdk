using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record DirectorySector
{
    [JsonPropertyName("sector")]
    public required string Sector
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("slug")]
    public required string Slug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total index-eligible symbols across all pages of the sector.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonPropertyName("top")]
    public required IReadOnlyList<DirectorySymbol> Top
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DirectorySector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sector.ValueEquals(other.Sector)
            && Slug.ValueEquals(other.Slug)
            && Count.ValueEquals(other.Count)
            && Top.ValueEquals(other.Top)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sector);
        hash.AddValue(Slug);
        hash.AddValue(Count);
        hash.AddValue(Top);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
