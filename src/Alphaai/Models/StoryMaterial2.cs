using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;
using Alphaai.Core.Validation.Attributes;

namespace Alphaai.Models;

public record StoryMaterial2
{
    /// <summary>
    /// The article's uid — <c>/api/news/{uid}/</c> has the enriched row.
    /// </summary>
    [JsonPropertyName("uid")]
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
    /// Source domain.
    /// </summary>
    [JsonPropertyName("publisher")]
    public required string Publisher
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("time_published")]
    public required DateTimeOffset TimePublished { get; init; }

    /// <summary>
    /// The publisher's own URL of the article. For a PR Newswire release (<c>publisher</c> <c>prnewswire.com</c>) it is the release's permanent page on alphai.io.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("relevance_score")]
    [Minimum(1)]
    [Maximum(10)]
    public required int RelevanceScore { get; init; }

    /// <summary>
    /// Whether the article passes AlphAI's quality gate (relevance 7+, tickers, a news category, new information); the story page links such articles to their alphai.io page. Informational — the API serves every row regardless.
    /// </summary>
    [JsonPropertyName("seo_eligible")]
    public required bool SeoEligible { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
