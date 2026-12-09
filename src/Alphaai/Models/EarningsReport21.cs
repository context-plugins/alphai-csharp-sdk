using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// AlphAI's own structured analysis of an earnings release (SEC Form 8-K item 2.02, or Form 6-K for a foreign private issuer — half-year and full-year periods, IFRS and non-USD figures copied as reported), written by an LLM. Every figure is checked against the filing text before storage (the guided figures in <c>vs_prior_guidance</c> against the company's previous filing). A <c>key_metrics</c> or <c>segments</c> row holding a figure the filing does not print, or a <c>key_metrics</c> row whose value, prior period and printed change do not add up, is dropped. If a figure elsewhere in the read still cannot be matched after a second attempt, the read is published with <c>numbers_verified_from_document: false</c>. A figure in the metrics or the narrative can still be misread. Consensus estimates and price targets are omitted because they are not in the filing. MCP <c>alphai_article</c> returns the structured read; connector <c>fetch</c> includes its metrics, comparisons, segments, guidance and limitations in the citation-ready <c>text</c> when a completed read exists.
/// </summary>
public record EarningsReport21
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
    /// The company's own guidance from its previous earnings release, as AlphAI read it, set against the figure this release reports for the same metric and period. Filled when the previous outlook covered the period this release reports (a quarter, or the full year in a fourth-quarter or annual release); an annual outlook in a quarterly release is not compared. <c>actual</c> is a value of this read's own <c>key_metrics</c> or <c>segments</c>; <c>prior_guidance</c> was checked against the previous filing when that read was published.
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
    /// What the filing did NOT state, named rather than guessed. When the company's previous outlook was found but held nothing for this period, one item says so.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missing_items")]
    public IReadOnlyList<string>? MissingItems { get; init; }

    /// <summary>
    /// False when, after a second attempt, the read still holds a figure or a unit that could not be matched to the filing text, or the model itself reported one it could not confirm. Check such a read against the filing. True means the read passed the check, which allows one unmatched figure in the narrative of a first attempt; it does not mean each figure was read correctly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numbers_verified_from_document")]
    public bool? NumbersVerifiedFromDocument { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("table_scale")]
    public JsonElement? TableScale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EarningsReport21? other)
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
