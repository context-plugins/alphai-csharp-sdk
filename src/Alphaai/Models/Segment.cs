using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record Segment
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The segment's figure exactly as the filing printed it. A segment table names its unit in the header far more often than in the cell, so use the three companions below to compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revenue")]
    public string? Revenue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("yoy_change")]
    public string? YoyChange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("qoq_change")]
    public string? QoqChange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("driver")]
    public string? Driver { get; init; }

    /// <summary>
    /// <c>revenue</c> as a number at the face scale it was printed. Null when the field carries no figure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numeric")]
    public double? Numeric { get; init; }

    /// <summary>
    /// ISO-style currency code, <c>pct</c> for a percentage, null when the cell prints no currency (or holds a volume, such as units delivered).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scale")]
    public JsonElement? Scale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Segment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Revenue.ValueEquals(other.Revenue)
            && YoyChange.ValueEquals(other.YoyChange)
            && QoqChange.ValueEquals(other.QoqChange)
            && Driver.ValueEquals(other.Driver)
            && Numeric.ValueEquals(other.Numeric)
            && Unit.ValueEquals(other.Unit)
            && Scale.ValueEquals(other.Scale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Revenue);
        hash.AddValue(YoyChange);
        hash.AddValue(QoqChange);
        hash.AddValue(Driver);
        hash.AddValue(Numeric);
        hash.AddValue(Unit);
        hash.AddValue(Scale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
