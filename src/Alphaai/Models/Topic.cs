using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record Topic
{
    [JsonPropertyName("topic")]
    public required string TopicValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("relevance")]
    public required double Relevance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
