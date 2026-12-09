using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// v1 covers US releases only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CountryGetApiCalendar>))]
public sealed class CountryGetApiCalendar : OpenStringEnum<CountryGetApiCalendar>
{
    private CountryGetApiCalendar(string value) : base(value)
    {
    }

    public static readonly CountryGetApiCalendar Us = new("US");

    public TResult Match<TResult>(Func<TResult> onUs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Us => onUs(),
            _ => otherwise(Value)
        };

    public void Match(Action onUs, Action<string> otherwise)
    {
        if (this == Us) onUs();
        else otherwise(Value);
    }
}
