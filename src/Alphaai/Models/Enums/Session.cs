using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Expected session when the source states one, never an exact time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Session>))]
public sealed class Session : OpenStringEnum<Session>
{
    private Session(string value) : base(value)
    {
    }

    public static readonly Session BeforeOpen = new("before_open");

    public static readonly Session AfterClose = new("after_close");

    public TResult Match<TResult>(Func<TResult> onBeforeOpen,
        Func<TResult> onAfterClose,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BeforeOpen => onBeforeOpen(),
            _ when this == AfterClose => onAfterClose(),
            _ => otherwise(Value)
        };

    public void Match(Action onBeforeOpen, Action onAfterClose, Action<string> otherwise)
    {
        if (this == BeforeOpen) onBeforeOpen();
        else if (this == AfterClose) onAfterClose();
        else otherwise(Value);
    }
}
