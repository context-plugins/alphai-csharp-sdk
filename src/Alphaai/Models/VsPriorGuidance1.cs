using System.Text.Json.Serialization;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record VsPriorGuidance1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metric")]
    public string? Metric { get; init; }

    /// <summary>
    /// Guided figure or range
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prior_guidance")]
    public string? PriorGuidance { get; init; }

    /// <summary>
    /// The reported figure
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actual")]
    public string? Actual { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verdict")]
    public Verdict1? Verdict { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
