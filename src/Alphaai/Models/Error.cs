using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record Error
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? ErrorValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detail")]
    public string? Detail { get; init; }

    /// <summary>
    /// Machine-readable context on capped responses: the 429 carries <c>tier</c>, <c>limit_per_minute</c>, <c>limit_per_day</c>, <c>retry_after_seconds</c>; the archive 403 carries <c>reason: archive_horizon</c>, <c>tier</c>, <c>archive_days</c>. Both include an <c>upgrade</c> object (higher tiers' caps + <c>pricing_url</c>) for callers below Pro. A 400 caused by an unknown query parameter additionally carries <c>allowed_params</c> — the complete list this endpoint accepts, read straight off the endpoint's own schema — plus <c>docs</c>, a link to the developer reference. Individual entries in <c>extra.fields</c> may carry a did-you-mean hint in their <c>msg</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extra")]
    public IReadOnlyDictionary<string, JsonElement>? Extra
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Error? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && ErrorValue.ValueEquals(other.ErrorValue)
            && Detail.ValueEquals(other.Detail)
            && Extra.ValueEquals(other.Extra)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(ErrorValue);
        hash.AddValue(Detail);
        hash.AddValue(Extra);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
