using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Window ending at as_of, not at wall-clock now.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WindowGetRadarSnapshot>))]
public sealed class WindowGetRadarSnapshot : OpenStringEnum<WindowGetRadarSnapshot>
{
    private WindowGetRadarSnapshot(string value) : base(value)
    {
    }

    public static readonly WindowGetRadarSnapshot _4H = new("4h");

    public static readonly WindowGetRadarSnapshot _24H = new("24h");

    public TResult Match<TResult>(Func<TResult> on_4H, Func<TResult> on_24H, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _4H => on_4H(),
            _ when this == _24H => on_24H(),
            _ => otherwise(Value)
        };

    public void Match(Action on_4H, Action on_24H, Action<string> otherwise)
    {
        if (this == _4H) on_4H();
        else if (this == _24H) on_24H();
        else otherwise(Value);
    }
}
