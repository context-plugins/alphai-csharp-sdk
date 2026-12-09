using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record RadarClusterContext
{
    [JsonPropertyName("window_start")]
    public required DateTimeOffset WindowStart { get; init; }

    [JsonPropertyName("window_end")]
    public required DateTimeOffset WindowEnd { get; init; }

    [JsonPropertyName("known_at")]
    public required DateTimeOffset KnownAt { get; init; }

    [JsonPropertyName("buyers")]
    public required int Buyers { get; init; }

    [JsonPropertyName("officer_director_buyers")]
    public required int OfficerDirectorBuyers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pattern")]
    public Pattern2? Pattern { get; init; }

    [JsonPropertyName("filings_count")]
    public required int FilingsCount { get; init; }

    [JsonPropertyName("evidence")]
    public required IReadOnlyList<RadarClusterFiling> Evidence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("evidence_truncated")]
    public required bool EvidenceTruncated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RadarClusterContext? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WindowStart.ValueEquals(other.WindowStart)
            && WindowEnd.ValueEquals(other.WindowEnd)
            && KnownAt.ValueEquals(other.KnownAt)
            && Buyers.ValueEquals(other.Buyers)
            && OfficerDirectorBuyers.ValueEquals(other.OfficerDirectorBuyers)
            && Pattern.ValueEquals(other.Pattern)
            && FilingsCount.ValueEquals(other.FilingsCount)
            && Evidence.ValueEquals(other.Evidence)
            && EvidenceTruncated.ValueEquals(other.EvidenceTruncated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WindowStart);
        hash.AddValue(WindowEnd);
        hash.AddValue(KnownAt);
        hash.AddValue(Buyers);
        hash.AddValue(OfficerDirectorBuyers);
        hash.AddValue(Pattern);
        hash.AddValue(FilingsCount);
        hash.AddValue(Evidence);
        hash.AddValue(EvidenceTruncated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
