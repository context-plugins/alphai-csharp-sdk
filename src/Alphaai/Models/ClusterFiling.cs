using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;
using Alphaai.Core.Validation;
using Alphaai.Core.Validation.Attributes;

namespace Alphaai.Models;

public record ClusterFiling
{
    [JsonPropertyName("accession_number")]
    public required string AccessionNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("filed_at")]
    public required DateTimeOffset FiledAt { get; init; }

    /// <summary>
    /// The filing's EDGAR index page.
    /// </summary>
    [JsonPropertyName("sec_url")]
    [Format(FormatKind.Uri)]
    public required string SecUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
