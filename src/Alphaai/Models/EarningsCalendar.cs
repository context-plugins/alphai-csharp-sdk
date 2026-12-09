using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record EarningsCalendar
{
    /// <summary>
    /// First market day of the window.
    /// </summary>
    [JsonPropertyName("from_date")]
    public required DateTimeOffset FromDate { get; init; }

    /// <summary>
    /// Last market day of the window, exclusive.
    /// </summary>
    [JsonPropertyName("to_date")]
    public required DateTimeOffset ToDate { get; init; }

    [JsonPropertyName("items")]
    public required IReadOnlyList<EarningsCalendarItem> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EarningsCalendar? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FromDate.ValueEquals(other.FromDate)
            && ToDate.ValueEquals(other.ToDate)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FromDate);
        hash.AddValue(ToDate);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
