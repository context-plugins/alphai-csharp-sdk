using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record SnapshotPreviewDto
{
    [JsonPropertyName("snapshot_id")]
    public required string SnapshotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("methodology_version")]
    public required string MethodologyVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("research_only")]
    public bool? ResearchOnly { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("point_in_time")]
    public bool? PointInTime { get; init; } = false;

    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    [JsonPropertyName("preview_reference_at")]
    public required DateTimeOffset PreviewReferenceAt { get; init; }

    [JsonPropertyName("freshness")]
    public required RadarSnapshotFreshness Freshness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("access")]
    public required RadarSignalAccess Access
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("window")]
    public required Window Window
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("parameters")]
    public required RadarCalculationParams Parameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("limitations")]
    public required IReadOnlyList<string> Limitations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("input_hashes")]
    public required IReadOnlyDictionary<string, string> InputHashes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("universe")]
    public required int Universe { get; init; }

    [JsonPropertyName("summary")]
    public required RadarSnapshotSummary Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("watchlist_coverage")]
    public required RadarWatchlistCoverage WatchlistCoverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("total")]
    public required int Total { get; init; }

    [JsonPropertyName("offset")]
    public required int Offset { get; init; }

    [JsonPropertyName("next_offset")]
    public required int NextOffset { get; init; }

    [JsonPropertyName("next_cursor")]
    public required string NextCursor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("previous_cursor")]
    public required string PreviousCursor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("results")]
    public required IReadOnlyList<RadarReading> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_context")]
    public EventContextSnapshotPreviewDto? EventContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SnapshotPreviewDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapshotId.ValueEquals(other.SnapshotId)
            && MethodologyVersion.ValueEquals(other.MethodologyVersion)
            && ResearchOnly.ValueEquals(other.ResearchOnly)
            && PointInTime.ValueEquals(other.PointInTime)
            && AsOf.ValueEquals(other.AsOf)
            && PreviewReferenceAt.ValueEquals(other.PreviewReferenceAt)
            && Freshness.ValueEquals(other.Freshness)
            && Access.ValueEquals(other.Access)
            && Window.ValueEquals(other.Window)
            && Parameters.ValueEquals(other.Parameters)
            && Limitations.ValueEquals(other.Limitations)
            && InputHashes.ValueEquals(other.InputHashes)
            && Universe.ValueEquals(other.Universe)
            && Summary.ValueEquals(other.Summary)
            && WatchlistCoverage.ValueEquals(other.WatchlistCoverage)
            && Total.ValueEquals(other.Total)
            && Offset.ValueEquals(other.Offset)
            && NextOffset.ValueEquals(other.NextOffset)
            && NextCursor.ValueEquals(other.NextCursor)
            && PreviousCursor.ValueEquals(other.PreviousCursor)
            && Results.ValueEquals(other.Results)
            && EventContext.ValueEquals(other.EventContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapshotId);
        hash.AddValue(MethodologyVersion);
        hash.AddValue(ResearchOnly);
        hash.AddValue(PointInTime);
        hash.AddValue(AsOf);
        hash.AddValue(PreviewReferenceAt);
        hash.AddValue(Freshness);
        hash.AddValue(Access);
        hash.AddValue(Window);
        hash.AddValue(Parameters);
        hash.AddValue(Limitations);
        hash.AddValue(InputHashes);
        hash.AddValue(Universe);
        hash.AddValue(Summary);
        hash.AddValue(WatchlistCoverage);
        hash.AddValue(Total);
        hash.AddValue(Offset);
        hash.AddValue(NextOffset);
        hash.AddValue(NextCursor);
        hash.AddValue(PreviousCursor);
        hash.AddValue(Results);
        hash.AddValue(EventContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
