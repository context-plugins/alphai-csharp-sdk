using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Filters the paginated <c>events</c> list only; the first page's aggregates always cover both sides.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side2GetApiSymbolsByTickerInsiderTrades>))]
public sealed class Side2GetApiSymbolsByTickerInsiderTrades : OpenStringEnum<Side2GetApiSymbolsByTickerInsiderTrades>
{
    private Side2GetApiSymbolsByTickerInsiderTrades(string value) : base(value)
    {
    }

    public static readonly Side2GetApiSymbolsByTickerInsiderTrades Buy = new("buy");

    public static readonly Side2GetApiSymbolsByTickerInsiderTrades Sell = new("sell");

    public static readonly Side2GetApiSymbolsByTickerInsiderTrades All = new("all");

    public TResult Match<TResult>(Func<TResult> onBuy,
        Func<TResult> onSell,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Buy => onBuy(),
            _ when this == Sell => onSell(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onBuy, Action onSell, Action onAll, Action<string> otherwise)
    {
        if (this == Buy) onBuy();
        else if (this == Sell) onSell();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
