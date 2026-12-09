using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record ClusterBuyer
{
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("is_officer")]
    public required bool IsOfficer { get; init; }

    [JsonPropertyName("is_director")]
    public required bool IsDirector { get; init; }

    [JsonPropertyName("is_ten_percent_owner")]
    public required bool IsTenPercentOwner { get; init; }

    [JsonPropertyName("role")]
    public required Role Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reason")]
    public required JsonElement Reason { get; init; }

    [JsonPropertyName("duplicate_of")]
    public required string? DuplicateOf { get; init; }

    [JsonPropertyName("fills")]
    public required int Fills { get; init; }

    /// <summary>
    /// Sum of this buyer's priced fills (decimal string).
    /// </summary>
    [JsonPropertyName("usd")]
    public required string? Usd { get; init; }

    [JsonPropertyName("first_date")]
    public required DateTimeOffset FirstDate { get; init; }

    [JsonPropertyName("last_date")]
    public required DateTimeOffset LastDate { get; init; }

    /// <summary>
    /// The <c>uid</c>s of the insider news rows fronting this buyer's filings — fetch <c>/api/news/{uid}/</c> for the event.
    /// </summary>
    [JsonPropertyName("news_uids")]
    public required IReadOnlyList<string> NewsUids
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterBuyer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Title.ValueEquals(other.Title)
            && IsOfficer.ValueEquals(other.IsOfficer)
            && IsDirector.ValueEquals(other.IsDirector)
            && IsTenPercentOwner.ValueEquals(other.IsTenPercentOwner)
            && Role.ValueEquals(other.Role)
            && Reason.ValueEquals(other.Reason)
            && DuplicateOf.ValueEquals(other.DuplicateOf)
            && Fills.ValueEquals(other.Fills)
            && Usd.ValueEquals(other.Usd)
            && FirstDate.ValueEquals(other.FirstDate)
            && LastDate.ValueEquals(other.LastDate)
            && NewsUids.ValueEquals(other.NewsUids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Title);
        hash.AddValue(IsOfficer);
        hash.AddValue(IsDirector);
        hash.AddValue(IsTenPercentOwner);
        hash.AddValue(Role);
        hash.AddValue(Reason);
        hash.AddValue(DuplicateOf);
        hash.AddValue(Fills);
        hash.AddValue(Usd);
        hash.AddValue(FirstDate);
        hash.AddValue(LastDate);
        hash.AddValue(NewsUids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
