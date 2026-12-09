using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>story</c> collapses coverage of one event to a single representative row (the story root): syndicated reprints and independently written articles about the same event, matched on headline and lead similarity. Populates the <c>story_id</c>, <c>sources_count</c> and <c>sources</c> fields on each item. Omit for the full feed (every article, story fields <c>null</c>). Only <c>story</c> is accepted; any other value returns 400.
/// Note: row-level filters (<c>symbol</c>, <c>category</c>, <c>min_relevance</c>) apply to the story's representative root, so a story whose root does not match the filter is omitted entirely. The root is the best copy the enricher has seen: a later copy that outscores a weak root (one below 7) takes the root over, so a story's <c>story_id</c> and its place in the feed can move once to that copy; a root at 7 or above is never replaced. An 8-K that carries a press release as its exhibit is a member of that release's story (same issuer, the release's headline inside the filing, within 3 hours) when the release itself scores at or above the feed floor, so with <c>source_type=sec_form8k</c> a collapsed feed omits such filings — read them uncollapsed. A filing whose release scored below the floor stays its own story.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CollapseGetApiNews>))]
public sealed class CollapseGetApiNews : OpenStringEnum<CollapseGetApiNews>
{
    private CollapseGetApiNews(string value) : base(value)
    {
    }

    public static readonly CollapseGetApiNews Story = new("story");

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
