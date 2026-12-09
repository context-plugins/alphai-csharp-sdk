using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record KeyMetric
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The figure exactly as the filing printed it — this is the string that was verified against the document, so a table in millions arrives as <c>$19,345</c> and a press-release line as <c>$6.76 billion</c>. Use the three companions below to compute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basis")]
    public Basis? Basis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prior_year")]
    public string? PriorYear { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prior_quarter")]
    public string? PriorQuarter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("yoy_change")]
    public string? YoyChange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("qoq_change")]
    public string? QoqChange { get; init; }

    /// <summary>
    /// <c>value</c> as a number at the face scale it was printed, sign applied (<c>$(5,396)</c> → -5396). Null when <c>value</c> carries no figure. The amount in base units is <c>numeric</c> × the <c>scale</c> multiplier (thousands 1e3, millions 1e6, billions 1e9).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numeric")]
    public double? Numeric { get; init; }

    /// <summary>
    /// ISO-style currency code (<c>USD</c>, <c>EUR</c>, <c>TWD</c>, <c>CNY</c>, …), <c>pct</c> for a percentage, <c>bp</c> for basis points, null for a plain count (shares, units, multiples).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scale")]
    public JsonElement? Scale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KeyMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Value.ValueEquals(other.Value)
            && Basis.ValueEquals(other.Basis)
            && PriorYear.ValueEquals(other.PriorYear)
            && PriorQuarter.ValueEquals(other.PriorQuarter)
            && YoyChange.ValueEquals(other.YoyChange)
            && QoqChange.ValueEquals(other.QoqChange)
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
        hash.AddValue(Value);
        hash.AddValue(Basis);
        hash.AddValue(PriorYear);
        hash.AddValue(PriorQuarter);
        hash.AddValue(YoyChange);
        hash.AddValue(QoqChange);
        hash.AddValue(Numeric);
        hash.AddValue(Unit);
        hash.AddValue(Scale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
