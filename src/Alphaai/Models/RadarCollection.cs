using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record RadarCollection
{
    [JsonPropertyName("status")]
    public required Status1 Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reasons")]
    public required IReadOnlyList<string> Reasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("required_channels")]
    public required IReadOnlyList<string> RequiredChannels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RadarCollection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Reasons.ValueEquals(other.Reasons)
            && RequiredChannels.ValueEquals(other.RequiredChannels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Reasons);
        hash.AddValue(RequiredChannels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
