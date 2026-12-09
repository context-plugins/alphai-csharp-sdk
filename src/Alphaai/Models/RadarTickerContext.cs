using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record RadarTickerContext
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cik")]
    public required int Cik { get; init; }

    [JsonPropertyName("status")]
    public required Status11 Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public Reason2? Reason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filings_count")]
    public int? FilingsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filings")]
    public IReadOnlyList<RadarFilingContext>? Filings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster_buys_count")]
    public int? ClusterBuysCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster_buys")]
    public IReadOnlyList<RadarClusterContext>? ClusterBuys { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RadarTickerContext? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Cik.ValueEquals(other.Cik)
            && Status.ValueEquals(other.Status)
            && Reason.ValueEquals(other.Reason)
            && FilingsCount.ValueEquals(other.FilingsCount)
            && Filings.ValueEquals(other.Filings)
            && ClusterBuysCount.ValueEquals(other.ClusterBuysCount)
            && ClusterBuys.ValueEquals(other.ClusterBuys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Cik);
        hash.AddValue(Status);
        hash.AddValue(Reason);
        hash.AddValue(FilingsCount);
        hash.AddValue(Filings);
        hash.AddValue(ClusterBuysCount);
        hash.AddValue(ClusterBuys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
