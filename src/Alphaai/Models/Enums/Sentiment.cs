using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// The summary's read of the event for this ticker — an editorial call, not a price label.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sentiment>))]
public sealed class Sentiment : OpenStringEnum<Sentiment>
{
    private Sentiment(string value) : base(value)
    {
    }

    public static readonly Sentiment Positive = new("positive");

    public static readonly Sentiment Neutral = new("neutral");

    public static readonly Sentiment Negative = new("negative");

    public TResult Match<TResult>(Func<TResult> onPositive,
        Func<TResult> onNeutral,
        Func<TResult> onNegative,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Positive => onPositive(),
            _ when this == Neutral => onNeutral(),
            _ when this == Negative => onNegative(),
            _ => otherwise(Value)
        };

    public void Match(Action onPositive, Action onNeutral, Action onNegative, Action<string> otherwise)
    {
        if (this == Positive) onPositive();
        else if (this == Neutral) onNeutral();
        else if (this == Negative) onNegative();
        else otherwise(Value);
    }
}
