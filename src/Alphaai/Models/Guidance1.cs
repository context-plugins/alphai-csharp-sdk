using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record Guidance1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period")]
    public string? Period { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revenue")]
    public string? Revenue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gross_margin")]
    public string? GrossMargin { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operating_expenses")]
    public string? OperatingExpenses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tax_rate")]
    public string? TaxRate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("other")]
    public IReadOnlyList<string>? Other { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Guidance1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Period.ValueEquals(other.Period)
            && Revenue.ValueEquals(other.Revenue)
            && GrossMargin.ValueEquals(other.GrossMargin)
            && OperatingExpenses.ValueEquals(other.OperatingExpenses)
            && TaxRate.ValueEquals(other.TaxRate)
            && Other.ValueEquals(other.Other)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Period);
        hash.AddValue(Revenue);
        hash.AddValue(GrossMargin);
        hash.AddValue(OperatingExpenses);
        hash.AddValue(TaxRate);
        hash.AddValue(Other);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
