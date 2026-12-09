using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Value-flow label; <c>transaction_code</c> carries the raw code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side1>))]
public sealed class Side1 : OpenStringEnum<Side1>
{
    private Side1(string value) : base(value)
    {
    }

    public static readonly Side1 Buy = new("buy");

    public static readonly Side1 Sell = new("sell");

    public TResult Match<TResult>(Func<TResult> onBuy, Func<TResult> onSell, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Buy => onBuy(),
            _ when this == Sell => onSell(),
            _ => otherwise(Value)
        };

    public void Match(Action onBuy, Action onSell, Action<string> otherwise)
    {
        if (this == Buy) onBuy();
        else if (this == Sell) onSell();
        else otherwise(Value);
    }
}
