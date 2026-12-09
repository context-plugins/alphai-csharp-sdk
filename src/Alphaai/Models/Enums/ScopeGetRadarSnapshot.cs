using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// market scans all tickers without a tier ticker cap. watchlist requires authentication and reads only the caller's existing saved symbols, matched exactly. An empty list returns no results. Existing watchlist entitlements apply (default Free 10, Basic/Pro unlimited); no separate Radar allowance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeGetRadarSnapshot>))]
public sealed class ScopeGetRadarSnapshot : OpenStringEnum<ScopeGetRadarSnapshot>
{
    private ScopeGetRadarSnapshot(string value) : base(value)
    {
    }

    public static readonly ScopeGetRadarSnapshot Market = new("market");

    public static readonly ScopeGetRadarSnapshot Watchlist = new("watchlist");

    public TResult Match<TResult>(Func<TResult> onMarket, Func<TResult> onWatchlist, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Market => onMarket(),
            _ when this == Watchlist => onWatchlist(),
            _ => otherwise(Value)
        };

    public void Match(Action onMarket, Action onWatchlist, Action<string> otherwise)
    {
        if (this == Market) onMarket();
        else if (this == Watchlist) onWatchlist();
        else otherwise(Value);
    }
}
