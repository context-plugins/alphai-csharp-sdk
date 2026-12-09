using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>story</c> collapses coverage of one event to its best-ranked article, with <c>story_id</c>, <c>sources_count</c> and <c>sources</c> on each item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CollapseGetApiNewsSearch>))]
public sealed class CollapseGetApiNewsSearch : OpenStringEnum<CollapseGetApiNewsSearch>
{
    private CollapseGetApiNewsSearch(string value) : base(value)
    {
    }

    public static readonly CollapseGetApiNewsSearch Story = new("story");

    public TResult Match<TResult>(Func<TResult> onStory, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Story => onStory(),
            _ => otherwise(Value)
        };

    public void Match(Action onStory, Action<string> otherwise)
    {
        if (this == Story) onStory();
        else otherwise(Value);
    }
}
