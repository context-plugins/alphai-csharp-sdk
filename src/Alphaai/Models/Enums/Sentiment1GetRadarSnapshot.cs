using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// all, positive (&gt;0.15), negative (&lt;-0.15), mixed (inclusive -0.15 through 0.15). Null metrics match only all.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sentiment1GetRadarSnapshot>))]
public sealed class Sentiment1GetRadarSnapshot : OpenStringEnum<Sentiment1GetRadarSnapshot>
{
    private Sentiment1GetRadarSnapshot(string value) : base(value)
    {
    }

    public static readonly Sentiment1GetRadarSnapshot All = new("all");

    public static readonly Sentiment1GetRadarSnapshot Positive = new("positive");

    public static readonly Sentiment1GetRadarSnapshot Negative = new("negative");

    public static readonly Sentiment1GetRadarSnapshot Mixed = new("mixed");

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
