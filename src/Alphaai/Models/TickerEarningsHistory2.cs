using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record TickerEarningsHistory2
{
    /// <summary>
    /// The requested ticker, normalized to upper case.
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Newest first, capped at 20. Empty when no read exists yet.
    /// </summary>
    [JsonPropertyName("reports")]
    public required IReadOnlyList<TickerEarningsReport> Reports
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Same field, same rules, as <c>next_report_date</c> on the symbol detail response: the next report date the source marks as confirmed, in America/New_York, or <c>null</c> when AlphAI holds no confirmed one. Never an estimate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_report_date")]
    public DateTimeOffset? NextReportDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TickerEarningsHistory2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Reports.ValueEquals(other.Reports)
            && NextReportDate.ValueEquals(other.NextReportDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Reports);
        hash.AddValue(NextReportDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
