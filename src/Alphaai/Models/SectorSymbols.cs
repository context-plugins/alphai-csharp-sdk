using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Core.Validation.Attributes;

namespace Alphaai.Models;

public record SectorSymbols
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
    /// Number of symbols on this page.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// Total index-eligible symbols in the sector.
    /// </summary>
    [JsonPropertyName("total_count")]
    public required int TotalCount { get; init; }

    [JsonPropertyName("page")]
    [Minimum(1)]
    public required int Page { get; init; }

    [JsonPropertyName("page_size")]
    public int PageSize { get; } = 500;

    [JsonPropertyName("has_next")]
    public required bool HasNext { get; init; }

    [JsonPropertyName("symbols")]
    public required IReadOnlyList<DirectorySymbol> Symbols
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SectorSymbols? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sector.ValueEquals(other.Sector)
            && Slug.ValueEquals(other.Slug)
            && Count.ValueEquals(other.Count)
            && TotalCount.ValueEquals(other.TotalCount)
            && Page.ValueEquals(other.Page)
            && PageSize.ValueEquals(other.PageSize)
            && HasNext.ValueEquals(other.HasNext)
            && Symbols.ValueEquals(other.Symbols)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sector);
        hash.AddValue(Slug);
        hash.AddValue(Count);
        hash.AddValue(TotalCount);
        hash.AddValue(Page);
        hash.AddValue(PageSize);
        hash.AddValue(HasNext);
        hash.AddValue(Symbols);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
