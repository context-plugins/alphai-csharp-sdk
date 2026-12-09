using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.AnyOf;

namespace Alphaai.Models;

public record ValidationError
{
    [JsonPropertyName("loc")]
    public required IReadOnlyList<Loc> Loc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("msg")]
    public required string Msg
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public JsonElement? Input { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ctx")]
    public IReadOnlyDictionary<string, JsonElement>? Ctx
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidationError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Loc.ValueEquals(other.Loc)
            && Msg.ValueEquals(other.Msg)
            && Type.ValueEquals(other.Type)
            && Input.ValueEquals(other.Input)
            && Ctx.ValueEquals(other.Ctx)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Loc);
        hash.AddValue(Msg);
        hash.AddValue(Type);
        hash.AddValue(Input);
        hash.AddValue(Ctx);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
