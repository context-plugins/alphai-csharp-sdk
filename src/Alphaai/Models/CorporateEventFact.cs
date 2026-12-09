using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;

namespace Alphaai.Models;

/// <summary>
/// One fact of a corporate event. <c>value</c> is the document's own wording; the numeric fields are parsed from it by AlphAI, so a number is never further from the document than the quote beside it.
/// </summary>
public record CorporateEventFact
{
    /// <summary>
    /// What the fact is. By event type — <c>exec_change</c>: <c>person_name</c>, <c>title</c>, <c>action</c>, <c>effective_date</c>, <c>successor_name</c>, <c>predecessor_name</c>; <c>m_and_a</c>: <c>counterparty</c>, <c>seller</c>, <c>deal_value</c>, <c>price_per_share</c>, <c>consideration</c>, <c>premium_pct</c>, <c>expected_close</c>, <c>stage</c>; <c>offering</c>: <c>instrument</c>, <c>gross_proceeds</c>, <c>shares</c>, <c>price_per_share</c>, <c>coupon_pct</c>, <c>maturity</c>, <c>upsized</c>, <c>use_of_proceeds</c>, <c>stage</c>; <c>debt_financing</c>: <c>instrument</c>, <c>amount</c>, <c>interest_rate</c>, <c>maturity</c>, <c>lender</c>; <c>dividend</c>: <c>amount_per_share</c>, <c>currency</c>, <c>frequency</c>, <c>kind</c>, <c>prior_amount_per_share</c>, <c>change_pct</c>, <c>record_date</c>, <c>payable_date</c>, <c>ex_date</c>; <c>buyback</c>: <c>authorization_amount</c>, <c>authorization_shares</c>, <c>prior_authorization_amount</c>, <c>is_increase</c>, <c>expires_at</c>, <c>pct_of_shares_outstanding</c>; <c>contract_award</c>: <c>counterparty</c>, <c>value</c>, <c>duration</c>, <c>scope</c>; <c>guidance_update</c>: <c>metric</c>, <c>period</c>, <c>new_value</c>, <c>prior_value</c>, <c>direction</c>; <c>stock_split</c>: <c>ratio</c>, <c>is_reverse</c>, <c>effective_date</c>; <c>listing_notice</c>: <c>exchange</c>, <c>kind</c>, <c>rule</c>; <c>restructuring</c>: <c>headcount_reduction</c>, <c>headcount_pct</c>, <c>charges</c>; <c>earnings_date</c>: <c>report_date</c>, <c>call_time</c>; <c>clinical_regulatory</c>: <c>product</c>, <c>milestone</c>, <c>indication</c>. A fact appears only when the document states it; percentages such as <c>premium_pct</c> or <c>pct_of_shares_outstanding</c> are never computed.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fact as the document words it (<c>$25 billion</c>, <c>Dec. 21, 2026</c>, <c>one-month term SOFR plus 110 basis points</c>) — a quote, not a paraphrase. For the enumerated facts it is the normalized value instead: <c>action</c> is one of <c>appointed</c>, <c>elected</c>, <c>resigned</c>, <c>retired</c>, <c>terminated</c>, <c>interim</c>, <c>promoted</c>; <c>consideration</c> <c>cash</c>, <c>stock</c>, <c>mixed</c>; <c>direction</c> <c>raise</c>, <c>lower</c>, <c>reaffirm</c>, <c>withdraw</c>, <c>initiate</c>, <c>narrow</c> (the company calls the range narrowed and neither raised nor lowered; its midpoint may still move, so compare <c>new_value</c> with <c>prior_value</c>); <c>frequency</c> <c>quarterly</c>, <c>monthly</c>, <c>semi-annual</c>, <c>annual</c>, <c>one-time</c>; dividend <c>kind</c> <c>regular</c>, <c>special</c>, <c>initiation</c>, <c>increase</c>, <c>cut</c>, <c>suspension</c>; listing <c>kind</c> <c>deficiency</c>, <c>regained_compliance</c>, <c>delisting</c>, <c>transfer</c>, <c>uplisting</c>; <c>milestone</c> <c>topline_data</c>, <c>fda_approval</c>, <c>crl</c>, <c>pdufa_date</c>, <c>nda_submission</c>, <c>trial_start</c>, <c>discontinuation</c>; <c>stage</c> as listed on <c>CorporateEvent.stage</c>; <c>is_increase</c>, <c>is_reverse</c>, <c>upsized</c> <c>true</c> or <c>false</c>; <c>currency</c> a lowercase ISO code.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The numeric value parsed from <c>value</c>, in the stated <c>scale</c> (<c>$340 million</c> → <c>340</c>, scale <c>millions</c>; <c>$0.21</c> → <c>0.21</c>). The low end when <c>value</c> is a range. <c>null</c> for text, dates and enumerated facts, and when the figure cannot be read without a guess.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number")]
    public double? Number { get; init; }

    /// <summary>
    /// The high end when <c>value</c> is a range (<c>$6.50 to $6.90</c> → <c>number</c> <c>6.5</c>, <c>number_high</c> <c>6.9</c>), in the same <c>scale</c> as <c>number</c> (<c>$950 million to $1.1 billion</c> → <c>950</c> and <c>1100</c>, <c>millions</c>); <c>null</c> for a single value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number_high")]
    public double? NumberHigh { get; init; }

    /// <summary>
    /// Unit of <c>number</c>: an ISO 4217 currency code (<c>USD</c>, <c>EUR</c>, <c>GBP</c>, <c>CAD</c>, <c>AUD</c>, <c>CHF</c>, <c>HKD</c>, …), <c>percent</c> or <c>bps</c> (basis points); <c>null</c> when the value states none, as for a share count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// Multiplier the document states next to the figure: <c>thousands</c>, <c>millions</c>, <c>billions</c> or <c>trillions</c>. <c>null</c> means <c>number</c> is the full figure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scale")]
    public string? Scale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
