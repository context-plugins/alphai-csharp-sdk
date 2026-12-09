using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>published</c> (default) is the reverse-chronological feed. <c>ingested</c> is delta-polling mode, with the same contract as on <c>/api/news/</c>: rows in the order they became available, ascending, <c>next_cursor</c> always returned (empty <c>results</c> = caught up), and all other filters applied unchanged. Prefer it for watching insider activity — a Form 4 is filed days after the trade it reports, so a new event routinely lands below the newest page of the publish-ordered feed and a poller reading only the head misses it. Cursors are mode-specific: a cursor is only valid with the sort mode that issued it (a mismatch returns 400).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sort1GetApiNewsInsider>))]
public sealed class Sort1GetApiNewsInsider : OpenStringEnum<Sort1GetApiNewsInsider>
{
    private Sort1GetApiNewsInsider(string value) : base(value)
    {
    }

    public static readonly Sort1GetApiNewsInsider Published = new("published");

    public static readonly Sort1GetApiNewsInsider Ingested = new("ingested");

    public TResult Match<TResult>(Func<TResult> onPublished,
        Func<TResult> onIngested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Published => onPublished(),
            _ when this == Ingested => onIngested(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublished, Action onIngested, Action<string> otherwise)
    {
        if (this == Published) onPublished();
        else if (this == Ingested) onIngested();
        else otherwise(Value);
    }
}
