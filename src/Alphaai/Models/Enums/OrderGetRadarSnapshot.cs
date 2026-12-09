using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// asc or desc (default). Missing metrics always remain last.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderGetRadarSnapshot>))]
public sealed class OrderGetRadarSnapshot : OpenStringEnum<OrderGetRadarSnapshot>
{
    private OrderGetRadarSnapshot(string value) : base(value)
    {
    }

    public static readonly OrderGetRadarSnapshot Asc = new("asc");

    public static readonly OrderGetRadarSnapshot Desc = new("desc");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
