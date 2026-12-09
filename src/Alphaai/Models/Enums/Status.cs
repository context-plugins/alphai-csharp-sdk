using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>reported</c> once the company's SEC filing has landed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Scheduled = new("scheduled");

    public static readonly Status Reported = new("reported");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onReported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Reported => onReported(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled, Action onReported, Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Reported) onReported();
        else otherwise(Value);
    }
}
