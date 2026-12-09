using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record EarningsPreviousRead
{
    /// <summary>
    /// The period that report covered.
    /// </summary>
    [JsonPropertyName("fiscal_period")]
    public required string FiscalPeriod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("published_at")]
    public required DateTimeOffset PublishedAt { get; init; }

    /// <summary>
    /// Our read's verdict on that report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verdict")]
    public string? Verdict { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guidance")]
    public JsonElement? Guidance { get; init; }

    [JsonPropertyName("what_to_watch")]
    [MaxLength(3)]
    public required IReadOnlyList<string> WhatToWatch
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EarningsPreviousRead? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FiscalPeriod.ValueEquals(other.FiscalPeriod)
            && PublishedAt.ValueEquals(other.PublishedAt)
            && Verdict.ValueEquals(other.Verdict)
            && Guidance.ValueEquals(other.Guidance)
            && WhatToWatch.ValueEquals(other.WhatToWatch)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FiscalPeriod);
        hash.AddValue(PublishedAt);
        hash.AddValue(Verdict);
        hash.AddValue(Guidance);
        hash.AddValue(WhatToWatch);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
