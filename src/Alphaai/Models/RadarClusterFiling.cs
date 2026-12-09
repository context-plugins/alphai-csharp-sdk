using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record RadarClusterFiling
{
    [JsonPropertyName("accession_number")]
    public required string AccessionNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("filed_at")]
    public required DateTimeOffset FiledAt { get; init; }

    [JsonPropertyName("sec_url")]
    public required string SecUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
