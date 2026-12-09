using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// One Form 4 economic event, same folding as the feed's <c>InsiderEvent</c> (a filing's whole tranche group: <c>shares</c> and <c>total_value_usd</c> are group sums, <c>avg_price_usd</c> is value-weighted over priced tranches, money and share fields are decimal STRINGS). Differences from the feed block: <c>side</c> here is only <c>buy</c> or <c>sell</c> (D counts as sell, see the endpoint description), and each event adds its stake impact, tranche count and the link to our enriched article.
/// </summary>
public record InsiderTradeEvent2
{
    [JsonPropertyName("side")]
    public required Side1 Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Raw SEC Form 4 transaction code (<c>P</c>, <c>S</c>, <c>D</c>).
    /// </summary>
    [JsonPropertyName("transaction_code")]
    public required string TransactionCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ownership_form")]
    public required OwnershipForm1 OwnershipForm
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Security class from the filing; empty when unreported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("security_title")]
    public string? SecurityTitle { get; init; }

    /// <summary>
    /// Total shares across the event's tranches (decimal string).
    /// </summary>
    [JsonPropertyName("shares")]
    public required string Shares
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Value-weighted average price per share over priced tranches. <c>null</c> when the filing prices no tranche.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_price_usd")]
    public string? AvgPriceUsd { get; init; }

    /// <summary>
    /// Total USD value across priced tranches (a lower bound when some tranches are unpriced). <c>null</c> when no tranche is priced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_value_usd")]
    public string? TotalValueUsd { get; init; }

    /// <summary>
    /// Fills folded into this event (a 10b5-1 ladder files many).
    /// </summary>
    [JsonPropertyName("tranche_count")]
    public required int TrancheCount { get; init; }

    /// <summary>
    /// Percent of the pre-event position this event moved, as a decimal string; sells are negative ("-26.0" = sold 26% of the stake). <c>null</c> when the pre-event position cannot be reconstructed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stake_change_pct")]
    public string? StakeChangePct { get; init; }

    /// <summary>
    /// True when any tranche executed under a pre-arranged 10b5-1 plan.
    /// </summary>
    [JsonPropertyName("is_10b5_1")]
    public required bool Is10B51 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decision")]
    public JsonElement? Decision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decision_reason")]
    public JsonElement? DecisionReason { get; init; }

    /// <summary>
    /// The filing missed the SEC's two-business-day deadline, computed the same way as the feed's <c>InsiderEvent.late_filing</c>.
    /// </summary>
    [JsonPropertyName("late_filing")]
    public required bool LateFiling { get; init; }

    [JsonPropertyName("insider_name")]
    public required string InsiderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("insider_title")]
    public required string InsiderTitle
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

    /// <summary>
    /// Date of the group's last fill (a ladder can span days).
    /// </summary>
    [JsonPropertyName("transaction_date")]
    public required DateTimeOffset TransactionDate { get; init; }

    /// <summary>
    /// When EDGAR accepted the filing (UTC).
    /// </summary>
    [JsonPropertyName("filed_at")]
    public required DateTimeOffset FiledAt { get; init; }

    /// <summary>
    /// Uid of the enriched news row fronting this event; matches <c>original.uid</c> in the feeds.
    /// </summary>
    [JsonPropertyName("news_uid")]
    public required string NewsUid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("news_title")]
    public required string NewsTitle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Publish time of the fronting news row.
    /// </summary>
    [JsonPropertyName("news_published")]
    public required DateTimeOffset NewsPublished { get; init; }

    /// <summary>
    /// Whether the alphai.io article page for <c>news_uid</c> exists. Events ingested by the historical backfill have no enriched article; render those without a link.
    /// </summary>
    [JsonPropertyName("has_article")]
    public required bool HasArticle { get; init; }

    /// <summary>
    /// Set when another filing reported the same block (the direct holder and each affiliated beneficial owner file their own Form 4 for one trade): the <c>news_uid</c> of the event that carries the block in <c>summary</c>, <c>series</c>, <c>series_weekly</c> and <c>chart_events</c>. This row stays in <c>events</c> as the real filing it is. <c>null</c> on every event that counts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duplicate_of")]
    public string? DuplicateOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InsiderTradeEvent2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Side.ValueEquals(other.Side)
            && TransactionCode.ValueEquals(other.TransactionCode)
            && OwnershipForm.ValueEquals(other.OwnershipForm)
            && SecurityTitle.ValueEquals(other.SecurityTitle)
            && Shares.ValueEquals(other.Shares)
            && AvgPriceUsd.ValueEquals(other.AvgPriceUsd)
            && TotalValueUsd.ValueEquals(other.TotalValueUsd)
            && TrancheCount.ValueEquals(other.TrancheCount)
            && StakeChangePct.ValueEquals(other.StakeChangePct)
            && Is10B51.ValueEquals(other.Is10B51)
            && Decision.ValueEquals(other.Decision)
            && DecisionReason.ValueEquals(other.DecisionReason)
            && LateFiling.ValueEquals(other.LateFiling)
            && InsiderName.ValueEquals(other.InsiderName)
            && InsiderTitle.ValueEquals(other.InsiderTitle)
            && IsOfficer.ValueEquals(other.IsOfficer)
            && IsDirector.ValueEquals(other.IsDirector)
            && IsTenPercentOwner.ValueEquals(other.IsTenPercentOwner)
            && TransactionDate.ValueEquals(other.TransactionDate)
            && FiledAt.ValueEquals(other.FiledAt)
            && NewsUid.ValueEquals(other.NewsUid)
            && NewsTitle.ValueEquals(other.NewsTitle)
            && NewsPublished.ValueEquals(other.NewsPublished)
            && HasArticle.ValueEquals(other.HasArticle)
            && DuplicateOf.ValueEquals(other.DuplicateOf)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Side);
        hash.AddValue(TransactionCode);
        hash.AddValue(OwnershipForm);
        hash.AddValue(SecurityTitle);
        hash.AddValue(Shares);
        hash.AddValue(AvgPriceUsd);
        hash.AddValue(TotalValueUsd);
        hash.AddValue(TrancheCount);
        hash.AddValue(StakeChangePct);
        hash.AddValue(Is10B51);
        hash.AddValue(Decision);
        hash.AddValue(DecisionReason);
        hash.AddValue(LateFiling);
        hash.AddValue(InsiderName);
        hash.AddValue(InsiderTitle);
        hash.AddValue(IsOfficer);
        hash.AddValue(IsDirector);
        hash.AddValue(IsTenPercentOwner);
        hash.AddValue(TransactionDate);
        hash.AddValue(FiledAt);
        hash.AddValue(NewsUid);
        hash.AddValue(NewsTitle);
        hash.AddValue(NewsPublished);
        hash.AddValue(HasArticle);
        hash.AddValue(DuplicateOf);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
