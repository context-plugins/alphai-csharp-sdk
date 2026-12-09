using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Pattern2>))]
public sealed class Pattern2 : OpenStringEnum<Pattern2>
{
    private Pattern2(string value) : base(value)
    {
    }

    public static readonly Pattern2 OpenMarket = new("open_market");

    public TResult Match<TResult>(Func<TResult> onOpenMarket, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenMarket => onOpenMarket(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenMarket, Action<string> otherwise)
    {
        if (this == OpenMarket) onOpenMarket();
        else otherwise(Value);
    }
}
