using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>found</c>: <c>story</c> is filled. <c>merged</c>: this story was folded into another one, <c>redirect_to</c> is its id. <c>not_a_story</c>: the id belongs to an article only one publisher carried, <c>article</c> names it. (An unknown id is a 404, not a status.)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status3>))]
public sealed class Status3 : OpenStringEnum<Status3>
{
    private Status3(string value) : base(value)
    {
    }

    public static readonly Status3 Found = new("found");

    public static readonly Status3 Merged = new("merged");

    public static readonly Status3 NotAStory = new("not_a_story");

    public TResult Match<TResult>(Func<TResult> onFound,
        Func<TResult> onMerged,
        Func<TResult> onNotAStory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Found => onFound(),
            _ when this == Merged => onMerged(),
            _ when this == NotAStory => onNotAStory(),
            _ => otherwise(Value)
        };

    public void Match(Action onFound, Action onMerged, Action onNotAStory, Action<string> otherwise)
    {
        if (this == Found) onFound();
        else if (this == Merged) onMerged();
        else if (this == NotAStory) onNotAStory();
        else otherwise(Value);
    }
}
