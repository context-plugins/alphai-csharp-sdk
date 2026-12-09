using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Reason11>))]
public sealed class Reason11 : OpenStringEnum<Reason11>
{
    private Reason11(string value) : base(value)
    {
    }

    public static readonly Reason11 Disabled = new("disabled");

    public static readonly Reason11 Missing = new("missing");

    public static readonly Reason11 Stale = new("stale");

    public static readonly Reason11 Future = new("future");

    public static readonly Reason11 Invalid = new("invalid");

    public static readonly Reason11 ReadFailed = new("read_failed");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onMissing,
        Func<TResult> onStale,
        Func<TResult> onFuture,
        Func<TResult> onInvalid,
        Func<TResult> onReadFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Missing => onMissing(),
            _ when this == Stale => onStale(),
            _ when this == Future => onFuture(),
            _ when this == Invalid => onInvalid(),
            _ when this == ReadFailed => onReadFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled,
        Action onMissing,
        Action onStale,
        Action onFuture,
        Action onInvalid,
        Action onReadFailed,
        Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Missing) onMissing();
        else if (this == Stale) onStale();
        else if (this == Future) onFuture();
        else if (this == Invalid) onInvalid();
        else if (this == ReadFailed) onReadFailed();
        else otherwise(Value);
    }
}
