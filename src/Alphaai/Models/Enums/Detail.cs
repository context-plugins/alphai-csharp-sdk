using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Detail>))]
public sealed class Detail : OpenStringEnum<Detail>
{
    private Detail(string value) : base(value)
    {
    }

    public static readonly Detail Compact = new("compact");

    public static readonly Detail Full = new("full");

    public TResult Match<TResult>(Func<TResult> onCompact, Func<TResult> onFull, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compact => onCompact(),
            _ when this == Full => onFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompact, Action onFull, Action<string> otherwise)
    {
        if (this == Compact) onCompact();
        else if (this == Full) onFull();
        else otherwise(Value);
    }
}
