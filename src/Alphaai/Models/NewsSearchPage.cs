using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record NewsSearchPage
{
    /// <summary>
    /// Feed items in rank order, each with <c>search_match</c>.
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<RichNewsArticle> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Pass back as <c>cursor</c> for the next page; <c>null</c> past the 200-match bound.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Items on this page.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// Visible matches in the bounded candidate set (at most 200); never a global total.
    /// </summary>
    [JsonPropertyName("matched")]
    public required int Matched { get; init; }

    [JsonPropertyName("query")]
    public required Query Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NewsSearchPage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Results.ValueEquals(other.Results)
            && NextCursor.ValueEquals(other.NextCursor)
            && Count.ValueEquals(other.Count)
            && Matched.ValueEquals(other.Matched)
            && Query.ValueEquals(other.Query)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Results);
        hash.AddValue(NextCursor);
        hash.AddValue(Count);
        hash.AddValue(Matched);
        hash.AddValue(Query);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
