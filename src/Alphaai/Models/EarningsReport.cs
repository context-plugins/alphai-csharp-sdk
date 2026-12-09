using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// AlphAI's own structured analysis of an earnings release (SEC Form 8-K item 2.02, or Form 6-K for a foreign private issuer — half-year and full-year periods, IFRS and non-USD figures copied as reported). Every figure was cross-checked against the filing text before storage; consensus estimates and price targets are omitted because they are not in the filing. MCP <c>alphai_article</c> returns the structured read; connector <c>fetch</c> includes its metrics, comparisons, segments, guidance and limitations in the citation-ready <c>text</c> when a completed read exists.
/// </summary>
public record EarningsReport
{
    [JsonPropertyName("company")]
    public required string Company
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_end")]
    public string? PeriodEnd { get; init; }

    [JsonPropertyName("headline")]
    public required string Headline
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("verdict")]
    public required Verdict Verdict
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verdict_reason")]
    public string? VerdictReason { get; init; }

    [JsonPropertyName("key_metrics")]
    public required IReadOnlyList<KeyMetric> KeyMetrics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segments")]
    public IReadOnlyList<Segment>? Segments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guidance")]
    public JsonElement? Guidance { get; init; }

    /// <summary>
    /// Reported figure vs the company's own prior outlook, when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vs_prior_guidance")]
    public IReadOnlyList<VsPriorGuidance>? VsPriorGuidance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capital_returns")]
    public IReadOnlyList<string>? CapitalReturns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("balance_sheet_cash_flow")]
    public IReadOnlyList<string>? BalanceSheetCashFlow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("drivers")]
    public IReadOnlyList<string>? Drivers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("concerns")]
    public IReadOnlyList<string>? Concerns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("what_to_watch")]
    public IReadOnlyList<string>? WhatToWatch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quotes")]
    public IReadOnlyList<Quote>? Quotes { get; init; }

    /// <summary>
    /// Several paragraphs of grounded analysis.
    /// </summary>
    [JsonPropertyName("analysis")]
    public required string Analysis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What the filing did NOT state, named rather than guessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missing_items")]
    public IReadOnlyList<string>? MissingItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numbers_verified_from_document")]
    public bool? NumbersVerifiedFromDocument { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("table_scale")]
    public JsonElement? TableScale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EarningsReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Company.ValueEquals(other.Company)
            && Ticker.ValueEquals(other.Ticker)
            && FiscalPeriod.ValueEquals(other.FiscalPeriod)
            && PeriodEnd.ValueEquals(other.PeriodEnd)
            && Headline.ValueEquals(other.Headline)
            && Verdict.ValueEquals(other.Verdict)
            && VerdictReason.ValueEquals(other.VerdictReason)
            && KeyMetrics.ValueEquals(other.KeyMetrics)
            && Segments.ValueEquals(other.Segments)
            && Guidance.ValueEquals(other.Guidance)
            && VsPriorGuidance.ValueEquals(other.VsPriorGuidance)
            && CapitalReturns.ValueEquals(other.CapitalReturns)
            && BalanceSheetCashFlow.ValueEquals(other.BalanceSheetCashFlow)
            && Drivers.ValueEquals(other.Drivers)
            && Concerns.ValueEquals(other.Concerns)
            && WhatToWatch.ValueEquals(other.WhatToWatch)
            && Quotes.ValueEquals(other.Quotes)
            && Analysis.ValueEquals(other.Analysis)
            && MissingItems.ValueEquals(other.MissingItems)
            && NumbersVerifiedFromDocument.ValueEquals(other.NumbersVerifiedFromDocument)
            && TableScale.ValueEquals(other.TableScale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Company);
        hash.AddValue(Ticker);
        hash.AddValue(FiscalPeriod);
        hash.AddValue(PeriodEnd);
        hash.AddValue(Headline);
        hash.AddValue(Verdict);
        hash.AddValue(VerdictReason);
        hash.AddValue(KeyMetrics);
        hash.AddValue(Segments);
        hash.AddValue(Guidance);
        hash.AddValue(VsPriorGuidance);
        hash.AddValue(CapitalReturns);
        hash.AddValue(BalanceSheetCashFlow);
        hash.AddValue(Drivers);
        hash.AddValue(Concerns);
        hash.AddValue(WhatToWatch);
        hash.AddValue(Quotes);
        hash.AddValue(Analysis);
        hash.AddValue(MissingItems);
        hash.AddValue(NumbersVerifiedFromDocument);
        hash.AddValue(TableScale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
