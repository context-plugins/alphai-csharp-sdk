using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// score, stories (total), model_stories, sentiment or sentiment_change (current minus prior window). Missing values last; ties use total story count then ticker.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sort2GetRadarSnapshot>))]
public sealed class Sort2GetRadarSnapshot : OpenStringEnum<Sort2GetRadarSnapshot>
{
    private Sort2GetRadarSnapshot(string value) : base(value)
    {
    }

    public static readonly Sort2GetRadarSnapshot Score = new("score");

    public static readonly Sort2GetRadarSnapshot Stories = new("stories");

    public static readonly Sort2GetRadarSnapshot ModelStories = new("model_stories");

    public static readonly Sort2GetRadarSnapshot Sentiment = new("sentiment");

    public static readonly Sort2GetRadarSnapshot SentimentChange = new("sentiment_change");

    public TResult Match<TResult>(Func<TResult> onScore,
        Func<TResult> onStories,
        Func<TResult> onModelStories,
        Func<TResult> onSentiment,
        Func<TResult> onSentimentChange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Score => onScore(),
            _ when this == Stories => onStories(),
            _ when this == ModelStories => onModelStories(),
            _ when this == Sentiment => onSentiment(),
            _ when this == SentimentChange => onSentimentChange(),
            _ => otherwise(Value)
        };

    public void Match(Action onScore,
        Action onStories,
        Action onModelStories,
        Action onSentiment,
        Action onSentimentChange,
        Action<string> otherwise)
    {
        if (this == Score) onScore();
        else if (this == Stories) onStories();
        else if (this == ModelStories) onModelStories();
        else if (this == Sentiment) onSentiment();
        else if (this == SentimentChange) onSentimentChange();
        else otherwise(Value);
    }
}
