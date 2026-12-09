using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// One published AlphAI earnings read in a ticker's history.
/// </summary>
public record TickerEarningsReport
{
    /// <summary>
    /// Article uid; the same read is served inline by /api/news/{uid}/.
    /// </summary>
    [JsonPropertyName("uid")]
    public required string Uid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("time_published")]
    public required DateTimeOffset TimePublished { get; init; }

    /// <summary>
    /// The filing's own title.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source_type")]
    public required SourceType1 SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The share class the filing was actually made under, which is not always the one requested — SEC-sourced rows tag one class per issuer, so a GOOGL request carries reads filed under GOOG.
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fiscal_period")]
    public required string FiscalPeriod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("analysis")]
    public required Analysis Analysis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
