using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record RichNewsArticle2
{
    [JsonPropertyName("original")]
    public required OriginalRichNewsArticle2 Original
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("enrichment")]
    public required EnrichedArticle Enrichment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("search_match")]
    public JsonElement? SearchMatch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("earnings")]
    public JsonElement? Earnings { get; init; }

    /// <summary>
    /// The story this article belongs to: a permanent key, the same value for a given story on every surface (<c>/api/news/</c>, search, trending, the MCP tools and <c>/api/stories/</c>) and across calls. Filled on every row of <c>/api/news/</c> and <c>/api/news/search/</c> since 1.49.0, and always on <c>/api/news/trending/</c>; a lone article is a story of one and names itself. The value is the <c>uid</c> of the story's first root article and does not change when a stronger copy later takes the root over or two stories merge (before 1.49.0 it followed the live root and could move once). Resolve it with <c>/api/stories/{story_id}/</c>: <c>found</c> is a story summarised from two or more publishers, <c>not_a_story</c> means one publisher carried the event (<c>/api/news/{uid}/</c> has the article), <c>merged</c> names the surviving story. <c>/api/news/{uid}/</c> carries it too; null only on <c>/api/news/{uid}/related/</c>. The <c>sources_count</c> / <c>sources</c> pair stays collapse-only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("story_id")]
    public string? StoryId { get; init; }

    /// <summary>
    /// Story-collapsed responses only. Number of distinct outlets (source domains) covering this story; the same outlet running it more than once counts once. Most stories are carried by a single outlet, so this is usually 1. Treat a value above 1 as the signal, not the number itself. May exceed the length of <c>sources</c>, which is capped at 10. <c>null</c> in the default feed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources_count")]
    public int? SourcesCount { get; init; }

    /// <summary>
    /// Story-collapsed responses only. Distinct source domains covering this story, in first-appearance order, capped at 10. <c>null</c> in the default feed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<string>? Sources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insider")]
    public JsonElement? Insider { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filing")]
    public JsonElement? Filing { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event")]
    public JsonElement? Event { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RichNewsArticle2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Original.ValueEquals(other.Original)
            && Enrichment.ValueEquals(other.Enrichment)
            && SearchMatch.ValueEquals(other.SearchMatch)
            && Earnings.ValueEquals(other.Earnings)
            && StoryId.ValueEquals(other.StoryId)
            && SourcesCount.ValueEquals(other.SourcesCount)
            && Sources.ValueEquals(other.Sources)
            && Insider.ValueEquals(other.Insider)
            && Filing.ValueEquals(other.Filing)
            && Event.ValueEquals(other.Event)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Original);
        hash.AddValue(Enrichment);
        hash.AddValue(SearchMatch);
        hash.AddValue(Earnings);
        hash.AddValue(StoryId);
        hash.AddValue(SourcesCount);
        hash.AddValue(Sources);
        hash.AddValue(Insider);
        hash.AddValue(Filing);
        hash.AddValue(Event);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
