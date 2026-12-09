using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Mode1>))]
public sealed class Mode1 : OpenStringEnum<Mode1>
{
    private Mode1(string value) : base(value)
    {
    }

    public static readonly Mode1 HistoricalPreview = new("historical_preview");

    public static readonly Mode1 Live = new("live");

    public TResult Match<TResult>(Func<TResult> onHistoricalPreview,
        Func<TResult> onLive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HistoricalPreview => onHistoricalPreview(),
            _ when this == Live => onLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onHistoricalPreview, Action onLive, Action<string> otherwise)
    {
        if (this == HistoricalPreview) onHistoricalPreview();
        else if (this == Live) onLive();
        else otherwise(Value);
    }
}
