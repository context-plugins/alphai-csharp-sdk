using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record StoryArticleRef
{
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

    [JsonPropertyName("time_published")]
    public required DateTimeOffset TimePublished { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
