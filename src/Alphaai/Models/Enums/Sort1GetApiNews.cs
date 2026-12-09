using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>published</c> (default) is the reverse-chronological feed. <c>ingested</c> is delta-polling mode: rows in the order they became available, ascending, with <c>next_cursor</c> always returned (empty <c>results</c> = caught up) — see the endpoint description. All other filters apply unchanged in both modes. Cursors are mode-specific: a cursor is only valid with the sort mode that issued it (a mismatch returns 400).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sort1GetApiNews>))]
public sealed class Sort1GetApiNews : OpenStringEnum<Sort1GetApiNews>
{
    private Sort1GetApiNews(string value) : base(value)
    {
    }

    public static readonly Sort1GetApiNews Published = new("published");

    public static readonly Sort1GetApiNews Ingested = new("ingested");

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
