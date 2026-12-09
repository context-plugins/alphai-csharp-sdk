using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>full</c> adds <c>previous_read</c> and <c>report_read</c> to each row.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailGetApiCalendarEarnings>))]
public sealed class DetailGetApiCalendarEarnings : OpenStringEnum<DetailGetApiCalendarEarnings>
{
    private DetailGetApiCalendarEarnings(string value) : base(value)
    {
    }

    public static readonly DetailGetApiCalendarEarnings Compact = new("compact");

    public static readonly DetailGetApiCalendarEarnings Full = new("full");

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
