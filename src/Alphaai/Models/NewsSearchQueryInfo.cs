using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// How <c>/api/news/search/</c> read the query.
/// </summary>
public record NewsSearchQueryInfo
{
    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sort")]
    public required Sort Sort
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The normalized words that were searched.
    /// </summary>
    [JsonPropertyName("terms")]
    public required IReadOnlyList<string> Terms
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// In <c>broadened</c> mode, the words at least one of which every row carries, when the search reports them; empty otherwise (the current engine does not — <c>search_match.terms_matched</c> on each item is the count to trust).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("required_terms")]
    public IReadOnlyList<string>? RequiredTerms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optional_terms")]
    public IReadOnlyList<string>? OptionalTerms { get; init; }

    /// <summary>
    /// Start of the searched window (your archive horizon, or <c>from_date</c> if later).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("window_from")]
    public DateTimeOffset? WindowFrom { get; init; }

    /// <summary>
    /// One sentence for an agent to act on — what selected the rows, and what they are not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NewsSearchQueryInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mode.ValueEquals(other.Mode)
            && Sort.ValueEquals(other.Sort)
            && Terms.ValueEquals(other.Terms)
            && RequiredTerms.ValueEquals(other.RequiredTerms)
            && OptionalTerms.ValueEquals(other.OptionalTerms)
            && WindowFrom.ValueEquals(other.WindowFrom)
            && Note.ValueEquals(other.Note)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mode);
        hash.AddValue(Sort);
        hash.AddValue(Terms);
        hash.AddValue(RequiredTerms);
        hash.AddValue(OptionalTerms);
        hash.AddValue(WindowFrom);
        hash.AddValue(Note);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
