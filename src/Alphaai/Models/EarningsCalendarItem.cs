using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Core.Validation.Attributes;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record EarningsCalendarItem
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sorted supported listings of this issuer, including ticker. Independent of the ticker filter; use these to match watchlist entries and deduplicate a report across batches. report_read.ticker still identifies the listing holding the read.
    /// </summary>
    [JsonPropertyName("listings")]
    [MinLength(1)]
    [UniqueItems]
    public required IReadOnlyList<string> Listings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("company")]
    public required string Company
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sector")]
    public string? Sector { get; init; }

    /// <summary>
    /// New York market day: the date the source holds or, once we hold a read of the report, the day its filing landed.
    /// </summary>
    [JsonPropertyName("report_date")]
    public required DateTimeOffset ReportDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("session")]
    public JsonElement? Session { get; init; }

    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// SEC acceptance time of the filing, once it has landed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reported_at")]
    public DateTimeOffset? ReportedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previous_read")]
    public JsonElement? PreviousRead { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("report_read")]
    public JsonElement? ReportRead { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EarningsCalendarItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Listings.ValueEquals(other.Listings)
            && Company.ValueEquals(other.Company)
            && Sector.ValueEquals(other.Sector)
            && ReportDate.ValueEquals(other.ReportDate)
            && Session.ValueEquals(other.Session)
            && Status.ValueEquals(other.Status)
            && ReportedAt.ValueEquals(other.ReportedAt)
            && PreviousRead.ValueEquals(other.PreviousRead)
            && ReportRead.ValueEquals(other.ReportRead)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Listings);
        hash.AddValue(Company);
        hash.AddValue(Sector);
        hash.AddValue(ReportDate);
        hash.AddValue(Session);
        hash.AddValue(Status);
        hash.AddValue(ReportedAt);
        hash.AddValue(PreviousRead);
        hash.AddValue(ReportRead);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
