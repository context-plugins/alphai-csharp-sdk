using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Core.Validation.Attributes;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// A story in a list (<c>/api/stories/top/</c>, <c>/api/stories/</c>): the summary's title and lead, the story's importance, breadth and timing.
/// </summary>
public record StoryCard
{
    /// <summary>
    /// Permanent story key — the <c>uid</c> of the story's first root article; the same value article rows carry in their <c>story_id</c>. Opens <c>/api/stories/{story_id}/</c>.
    /// </summary>
    [JsonPropertyName("story_id")]
    public required string StoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The summary's headline, written by AlphAI from the articles. In <c>preparing</c> state, the lead article's own headline.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One paragraph: what happened, with the figures. In <c>preparing</c> state, the lead article's collector summary.
    /// </summary>
    [JsonPropertyName("summary")]
    public required string Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How much the event matters, on the feed's 1-10 relevance scale: the median of each publisher's best-scored article on the event, rounded down — so one outlet's 9 does not lift a story every other outlet scored 7. Stories below 7 are not listed and carry no summary.
    /// </summary>
    [JsonPropertyName("importance")]
    [Minimum(1)]
    [Maximum(10)]
    public required int Importance { get; init; }

    /// <summary>
    /// The feed category of the story's root article (same 14 values as <c>enrichment.category</c>).
    /// </summary>
    [JsonPropertyName("category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Active tickers the story's articles are tagged with. Macro stories carry an empty list.
    /// </summary>
    [JsonPropertyName("tickers")]
    public required IReadOnlyList<string> Tickers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Distinct publishers (source domains) covering the story — always 2 or more.
    /// </summary>
    [JsonPropertyName("publishers")]
    public required int Publishers { get; init; }

    /// <summary>
    /// Articles in the story that the feed shows (<c>relevance_score &gt;= 4</c>), reprints included.
    /// </summary>
    [JsonPropertyName("materials")]
    public required int Materials { get; init; }

    /// <summary>
    /// Publication time of the story's earliest article.
    /// </summary>
    [JsonPropertyName("first_published_at")]
    public required DateTimeOffset? FirstPublishedAt { get; init; }

    /// <summary>
    /// Publication time of the story's latest article; <c>/api/stories/</c> is ordered by it.
    /// </summary>
    [JsonPropertyName("last_material_at")]
    public required DateTimeOffset? LastMaterialAt { get; init; }

    /// <summary>
    /// When the story's key facts last changed — a rewrite that only reworded the summary does not move it. The freshness Top stories rank by.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset? UpdatedAt { get; init; }

    [JsonPropertyName("summary_state")]
    public required SummaryState SummaryState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StoryCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StoryId.ValueEquals(other.StoryId)
            && Title.ValueEquals(other.Title)
            && Summary.ValueEquals(other.Summary)
            && Importance.ValueEquals(other.Importance)
            && Category.ValueEquals(other.Category)
            && Tickers.ValueEquals(other.Tickers)
            && Publishers.ValueEquals(other.Publishers)
            && Materials.ValueEquals(other.Materials)
            && FirstPublishedAt.ValueEquals(other.FirstPublishedAt)
            && LastMaterialAt.ValueEquals(other.LastMaterialAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && SummaryState.ValueEquals(other.SummaryState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StoryId);
        hash.AddValue(Title);
        hash.AddValue(Summary);
        hash.AddValue(Importance);
        hash.AddValue(Category);
        hash.AddValue(Tickers);
        hash.AddValue(Publishers);
        hash.AddValue(Materials);
        hash.AddValue(FirstPublishedAt);
        hash.AddValue(LastMaterialAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(SummaryState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
