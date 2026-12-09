using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Was the sale the insider's own decision? Read from the whole filing, in this order: the 10b5-1 checkbox; a footnote that names the mechanism (a plan, a tax sale on vesting, an exercise cover, a sale the insider did not control); then, for officers and for directors who are not 10% owners, the filing's own share arithmetic (what was sold against what vested or was exercised in the same filing). A sale none of these explains is <c>discretionary</c>. <c>discretionary</c>: the insider chose to sell. <c>plan_like</c>: the sale follows from a plan or from paperwork. <c>unknown</c>: the filing does not let us tell. An event with several sales is <c>discretionary</c> if any of them is, else <c>unknown</c> if any of them is, else <c>plan_like</c>. <c>null</c> when the event holds no sale (purchases, <c>D</c> and other codes are not labelled). The label can be revised when the reading rules improve: the feed always carries the current one, <c>sort=ingested</c> does not send a revised event again, and the single-article lookup <c>/api/news/{uid}/</c> is cached for long, so it can show an older label., The sale label, folded exactly like the feed's <c>InsiderEvent.decision</c>. <c>null</c> for an event without a sale (<c>transaction_code</c> <c>P</c> or <c>D</c>: a sale to the issuer counts as <c>sell</c> on this page but is not labelled).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Decision>))]
public sealed class Decision : OpenStringEnum<Decision>
{
    private Decision(string value) : base(value)
    {
    }

    public static readonly Decision Discretionary = new("discretionary");

    public static readonly Decision PlanLike = new("plan_like");

    public static readonly Decision Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onDiscretionary,
        Func<TResult> onPlanLike,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Discretionary => onDiscretionary(),
            _ when this == PlanLike => onPlanLike(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onDiscretionary, Action onPlanLike, Action onUnknown, Action<string> otherwise)
    {
        if (this == Discretionary) onDiscretionary();
        else if (this == PlanLike) onPlanLike();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
