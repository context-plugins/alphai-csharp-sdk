using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record RadarFilingContext
{
    [JsonPropertyName("form")]
    public required Form Form
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("accession_number")]
    public required string AccessionNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("filed_at")]
    public required DateTimeOffset FiledAt { get; init; }

    [JsonPropertyName("observed_at")]
    public required DateTimeOffset ObservedAt { get; init; }

    [JsonPropertyName("sec_url")]
    public required string SecUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("news_uid")]
    public required string NewsUid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Article title frozen at the context cutoff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("news_title")]
    public string? NewsTitle { get; init; }

    /// <summary>
    /// Article publication time for its AlphAI URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("news_published")]
    public DateTimeOffset? NewsPublished { get; init; }

    /// <summary>
    /// An enriched article existed before the context cutoff. False on older snapshots without metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_article")]
    public bool? HasArticle { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("items")]
    public IReadOnlyList<string>? Items { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primary_item")]
    public string? PrimaryItem { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_date")]
    public DateTimeOffset? EventDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public Kind? Kind { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_label")]
    public string? PeriodLabel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RadarFilingContext? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Form.ValueEquals(other.Form)
            && AccessionNumber.ValueEquals(other.AccessionNumber)
            && FiledAt.ValueEquals(other.FiledAt)
            && ObservedAt.ValueEquals(other.ObservedAt)
            && SecUrl.ValueEquals(other.SecUrl)
            && NewsUid.ValueEquals(other.NewsUid)
            && NewsTitle.ValueEquals(other.NewsTitle)
            && NewsPublished.ValueEquals(other.NewsPublished)
            && HasArticle.ValueEquals(other.HasArticle)
            && Items.ValueEquals(other.Items)
            && PrimaryItem.ValueEquals(other.PrimaryItem)
            && EventDate.ValueEquals(other.EventDate)
            && Kind.ValueEquals(other.Kind)
            && PeriodLabel.ValueEquals(other.PeriodLabel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Form);
        hash.AddValue(AccessionNumber);
        hash.AddValue(FiledAt);
        hash.AddValue(ObservedAt);
        hash.AddValue(SecUrl);
        hash.AddValue(NewsUid);
        hash.AddValue(NewsTitle);
        hash.AddValue(NewsPublished);
        hash.AddValue(HasArticle);
        hash.AddValue(Items);
        hash.AddValue(PrimaryItem);
        hash.AddValue(EventDate);
        hash.AddValue(Kind);
        hash.AddValue(PeriodLabel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
