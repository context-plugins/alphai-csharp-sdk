using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>format=csv</c> only. Why the file ended: <c>row_cap</c> (more rows exist; continue with <c>X-Alphai-Next-Cursor</c>), <c>archive_horizon</c> (the walk reached your plan's archive depth), or <c>false</c> (the file holds everything the filters select).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<XAlphaiTruncatedGetApiNewsInsider>))]
public sealed class XAlphaiTruncatedGetApiNewsInsider : OpenStringEnum<XAlphaiTruncatedGetApiNewsInsider>
{
    private XAlphaiTruncatedGetApiNewsInsider(string value) : base(value)
    {
    }

    public static readonly XAlphaiTruncatedGetApiNewsInsider RowCap = new("row_cap");

    public static readonly XAlphaiTruncatedGetApiNewsInsider ArchiveHorizon = new("archive_horizon");

    public static readonly XAlphaiTruncatedGetApiNewsInsider False = new("false");

    public TResult Match<TResult>(Func<TResult> onRowCap,
        Func<TResult> onArchiveHorizon,
        Func<TResult> onFalse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RowCap => onRowCap(),
            _ when this == ArchiveHorizon => onArchiveHorizon(),
            _ when this == False => onFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onRowCap, Action onArchiveHorizon, Action onFalse, Action<string> otherwise)
    {
        if (this == RowCap) onRowCap();
        else if (this == ArchiveHorizon) onArchiveHorizon();
        else if (this == False) onFalse();
        else otherwise(Value);
    }
}
