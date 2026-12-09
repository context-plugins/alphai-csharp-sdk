using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Core.Validation;
using Alphaai.Core.Validation.Attributes;

namespace Alphaai.Models;

/// <summary>
/// The article as fetched from the source. <c>raw_text</c> is intentionally NOT exposed here.
/// </summary>
public record OriginalArticle2
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    [JsonPropertyName("uid")]
    [RegularExpression("^[a-f0-9]{16}$")]
    public required string Uid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Where the article can be read: the publisher's own page. For a PR Newswire release (<c>source_domain</c> <c>prnewswire.com</c>) it is the release's permanent page on alphai.io with the licensed full text. For a Bloomberg row (<c>source_domain</c> <c>bloomberg.com</c>) it is the Bloomberg article, readable with a Bloomberg subscription.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("time_published")]
    public required DateTimeOffset TimePublished { get; init; }

    /// <summary>
    /// Article authors. On SEC Form 4 rows: every reporting owner of the filing, primary first — a joint filing by a holding vehicle and the person behind it lists both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authors")]
    public IReadOnlyList<string>? Authors { get; init; }

    /// <summary>
    /// AI-generated summary safe to redistribute. On a Bloomberg row it is a one-sentence restatement of the headline feed item, or the attributed headline itself when no restatement passed our checks.
    /// </summary>
    [JsonPropertyName("summary")]
    public required string Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("banner_image")]
    [Format(FormatKind.Uri)]
    public string? BannerImage { get; init; }

    [JsonPropertyName("source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_domain")]
    public string? SourceDomain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topics")]
    public IReadOnlyList<Topic>? Topics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tickers_sentiment")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? TickersSentiment
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownership_form")]
    public JsonElement? OwnershipForm { get; init; }

    /// <summary>
    /// When AlphAI received the article — NOT its publish time (that is <c>time_published</c>). Use it to judge how fresh a pickup is. Do not build "what's new" polling on this field; that is what <c>sort=ingested</c> on <c>/api/news/</c> and <c>/api/news/insider/</c> is for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Last time the stored article row was touched (including internal maintenance). Informational only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OriginalArticle2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Uid.ValueEquals(other.Uid)
            && Title.ValueEquals(other.Title)
            && Url.ValueEquals(other.Url)
            && TimePublished.ValueEquals(other.TimePublished)
            && Authors.ValueEquals(other.Authors)
            && Summary.ValueEquals(other.Summary)
            && BannerImage.ValueEquals(other.BannerImage)
            && Source.ValueEquals(other.Source)
            && SourceDomain.ValueEquals(other.SourceDomain)
            && Topics.ValueEquals(other.Topics)
            && TickersSentiment.ValueEquals(other.TickersSentiment)
            && OwnershipForm.ValueEquals(other.OwnershipForm)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Uid);
        hash.AddValue(Title);
        hash.AddValue(Url);
        hash.AddValue(TimePublished);
        hash.AddValue(Authors);
        hash.AddValue(Summary);
        hash.AddValue(BannerImage);
        hash.AddValue(Source);
        hash.AddValue(SourceDomain);
        hash.AddValue(Topics);
        hash.AddValue(TickersSentiment);
        hash.AddValue(OwnershipForm);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
