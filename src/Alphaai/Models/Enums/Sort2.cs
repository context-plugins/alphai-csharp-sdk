using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sort2>))]
public sealed class Sort2 : OpenStringEnum<Sort2>
{
    private Sort2(string value) : base(value)
    {
    }

    public static readonly Sort2 Score = new("score");

    public static readonly Sort2 Stories = new("stories");

    public static readonly Sort2 ModelStories = new("model_stories");

    public static readonly Sort2 Sentiment = new("sentiment");

    public static readonly Sort2 SentimentChange = new("sentiment_change");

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
