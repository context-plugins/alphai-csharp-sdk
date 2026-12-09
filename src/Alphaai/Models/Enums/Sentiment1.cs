using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sentiment1>))]
public sealed class Sentiment1 : OpenStringEnum<Sentiment1>
{
    private Sentiment1(string value) : base(value)
    {
    }

    public static readonly Sentiment1 All = new("all");

    public static readonly Sentiment1 Positive = new("positive");

    public static readonly Sentiment1 Negative = new("negative");

    public static readonly Sentiment1 Mixed = new("mixed");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onPositive,
        Func<TResult> onNegative,
        Func<TResult> onMixed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Positive => onPositive(),
            _ when this == Negative => onNegative(),
            _ when this == Mixed => onMixed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onPositive, Action onNegative, Action onMixed, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Positive) onPositive();
        else if (this == Negative) onNegative();
        else if (this == Mixed) onMixed();
        else otherwise(Value);
    }
}
