using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// What a story id resolves to. Exactly one of <c>story</c>, <c>redirect_to</c> and <c>article</c> is filled, according to <c>status</c>.
/// </summary>
public record StoryLookup
{
    [JsonPropertyName("status")]
    public required Status3 Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("story")]
    public JsonElement? Story { get; init; }

    /// <summary>
    /// The surviving story's id, when <c>status</c> is <c>merged</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirect_to")]
    public string? RedirectTo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("article")]
    public JsonElement? Article { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StoryLookup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Story.ValueEquals(other.Story)
            && RedirectTo.ValueEquals(other.RedirectTo)
            && Article.ValueEquals(other.Article)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Story);
        hash.AddValue(RedirectTo);
        hash.AddValue(Article);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
