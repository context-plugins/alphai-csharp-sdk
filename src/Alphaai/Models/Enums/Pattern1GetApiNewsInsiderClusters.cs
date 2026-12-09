using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>open_market</c> (default), <c>plan_or_offering</c>, <c>holders_only</c>, or <c>all</c>. Insiders taking a $70M IPO allocation is an event too; it is labeled, not hidden, when you ask for it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Pattern1GetApiNewsInsiderClusters>))]
public sealed class Pattern1GetApiNewsInsiderClusters : OpenStringEnum<Pattern1GetApiNewsInsiderClusters>
{
    private Pattern1GetApiNewsInsiderClusters(string value) : base(value)
    {
    }

    public static readonly Pattern1GetApiNewsInsiderClusters OpenMarket = new("open_market");

    public static readonly Pattern1GetApiNewsInsiderClusters PlanOrOffering = new("plan_or_offering");

    public static readonly Pattern1GetApiNewsInsiderClusters HoldersOnly = new("holders_only");

    public static readonly Pattern1GetApiNewsInsiderClusters All = new("all");

    public TResult Match<TResult>(Func<TResult> onOpenMarket,
        Func<TResult> onPlanOrOffering,
        Func<TResult> onHoldersOnly,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenMarket => onOpenMarket(),
            _ when this == PlanOrOffering => onPlanOrOffering(),
            _ when this == HoldersOnly => onHoldersOnly(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenMarket,
        Action onPlanOrOffering,
        Action onHoldersOnly,
        Action onAll,
        Action<string> otherwise)
    {
        if (this == OpenMarket) onOpenMarket();
        else if (this == PlanOrOffering) onPlanOrOffering();
        else if (this == HoldersOnly) onHoldersOnly();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
