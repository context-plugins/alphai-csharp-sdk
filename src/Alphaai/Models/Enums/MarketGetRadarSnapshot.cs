using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Filter within the selected scope; international includes all intl:* markets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketGetRadarSnapshot>))]
public sealed class MarketGetRadarSnapshot : OpenStringEnum<MarketGetRadarSnapshot>
{
    private MarketGetRadarSnapshot(string value) : base(value)
    {
    }

    public static readonly MarketGetRadarSnapshot All = new("all");

    public static readonly MarketGetRadarSnapshot UsEquity = new("us_equity");

    public static readonly MarketGetRadarSnapshot Crypto = new("crypto");

    public static readonly MarketGetRadarSnapshot International = new("international");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onUsEquity,
        Func<TResult> onCrypto,
        Func<TResult> onInternational,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == UsEquity => onUsEquity(),
            _ when this == Crypto => onCrypto(),
            _ when this == International => onInternational(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onUsEquity,
        Action onCrypto,
        Action onInternational,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == UsEquity) onUsEquity();
        else if (this == Crypto) onCrypto();
        else if (this == International) onInternational();
        else otherwise(Value);
    }
}
