using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// Another event reported in the same document as the main one.
/// </summary>
public record CorporateSecondaryEvent
{
    [JsonPropertyName("type")]
    public required CorporateEventType Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The facts of this event, quoted from the document.
    /// </summary>
    [JsonPropertyName("facts")]
    public required IReadOnlyList<CorporateEventFact> Facts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CorporateSecondaryEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Facts.ValueEquals(other.Facts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Facts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
