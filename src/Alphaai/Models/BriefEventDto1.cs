using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record BriefEventDto1
{
    [JsonPropertyName("uid")]
    public required string Uid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The story this event belongs to, the same key as <c>story_id</c> on every news row (the feeds, search, <c>/api/news/{uid}/</c>, trending and the MCP tools). Open it with <c>/api/stories/{story_id}/</c>. A Form 4 leg stays a separate event and names the story it belongs to. Before 1.63.0 the brief used the uid of the story's current root article, which did not open a story whose root had changed.
    /// </summary>
    [JsonPropertyName("story_id")]
    public required string StoryId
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

    [JsonPropertyName("summary")]
    public required string Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("article_url")]
    public required string ArticleUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source_domain")]
    public required string SourceDomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source_type")]
    public required string SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("time_published")]
    public required DateTimeOffset TimePublished { get; init; }

    [JsonPropertyName("matched_tickers")]
    public required IReadOnlyList<string> MatchedTickers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("relevance_score")]
    public required int RelevanceScore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("information_novelty")]
    public int? InformationNovelty { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionability")]
    public string? Actionability { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signals")]
    public IReadOnlyList<BriefSignalDto>? Signals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("earnings_available")]
    public bool? EarningsAvailable { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BriefEventDto1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uid.ValueEquals(other.Uid)
            && StoryId.ValueEquals(other.StoryId)
            && Title.ValueEquals(other.Title)
            && Summary.ValueEquals(other.Summary)
            && Url.ValueEquals(other.Url)
            && ArticleUrl.ValueEquals(other.ArticleUrl)
            && SourceDomain.ValueEquals(other.SourceDomain)
            && SourceType.ValueEquals(other.SourceType)
            && TimePublished.ValueEquals(other.TimePublished)
            && MatchedTickers.ValueEquals(other.MatchedTickers)
            && Category.ValueEquals(other.Category)
            && RelevanceScore.ValueEquals(other.RelevanceScore)
            && InformationNovelty.ValueEquals(other.InformationNovelty)
            && Actionability.ValueEquals(other.Actionability)
            && Signals.ValueEquals(other.Signals)
            && EarningsAvailable.ValueEquals(other.EarningsAvailable)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uid);
        hash.AddValue(StoryId);
        hash.AddValue(Title);
        hash.AddValue(Summary);
        hash.AddValue(Url);
        hash.AddValue(ArticleUrl);
        hash.AddValue(SourceDomain);
        hash.AddValue(SourceType);
        hash.AddValue(TimePublished);
        hash.AddValue(MatchedTickers);
        hash.AddValue(Category);
        hash.AddValue(RelevanceScore);
        hash.AddValue(InformationNovelty);
        hash.AddValue(Actionability);
        hash.AddValue(Signals);
        hash.AddValue(EarningsAvailable);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
