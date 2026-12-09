using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Why the event got its <c>decision</c>, taken from the largest sale that set it. With <c>plan_like</c>: <c>plan_10b5_1</c> (the 10b5-1 checkbox, or a footnote that places the sale under a pre-arranged plan, so it can appear with <c>is_10b5_1: false</c>), <c>tax_withholding</c> (shares sold to pay the tax on vesting), <c>exercise_cover</c> (the sale covers the cost of an option exercise and its tax), <c>stated_non_discretionary</c> (a footnote says the sale was automatic or outside the insider's discretion). With <c>discretionary</c>: <c>open_market</c> (no plan or paperwork explains the sale: nothing in the filing points to one, or the sale is far larger than what vested or was exercised), <c>exercise_and_sell</c> (options exercised and the exercised shares sold, beyond what covering the exercise needs), <c>sold_all_vested</c> (the shares sold plus those withheld for tax cover everything that vested). With <c>unknown</c>: <c>partial_vest_sale</c> (part of the newly vested shares sold, more than the tax alone would need, or on top of tax already withheld), <c>cover_ambiguous</c> (the sale could be an exercise cover at a high tax rate or a choice), <c>mixed_acquisitions</c> (the filing both vests shares and exercises options, so the sale cannot be tied to either), <c>price_disputed</c> (the filed price failed our price check, so the arithmetic is not trusted), <c>no_lines</c> (we do not hold the rest of the filing). <c>null</c> when <c>decision</c> is <c>null</c>, and for an <c>unknown</c> sale with no reason recorded., Why the event got its <c>decision</c>; the same values and meanings as the feed's <c>InsiderEvent.decision_reason</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DecisionReason>))]
public sealed class DecisionReason : OpenStringEnum<DecisionReason>
{
    private DecisionReason(string value) : base(value)
    {
    }

    public static readonly DecisionReason Plan10B51 = new("plan_10b5_1");

    public static readonly DecisionReason TaxWithholding = new("tax_withholding");

    public static readonly DecisionReason ExerciseCover = new("exercise_cover");

    public static readonly DecisionReason StatedNonDiscretionary = new("stated_non_discretionary");

    public static readonly DecisionReason OpenMarket = new("open_market");

    public static readonly DecisionReason ExerciseAndSell = new("exercise_and_sell");

    public static readonly DecisionReason SoldAllVested = new("sold_all_vested");

    public static readonly DecisionReason PartialVestSale = new("partial_vest_sale");

    public static readonly DecisionReason CoverAmbiguous = new("cover_ambiguous");

    public static readonly DecisionReason MixedAcquisitions = new("mixed_acquisitions");

    public static readonly DecisionReason PriceDisputed = new("price_disputed");

    public static readonly DecisionReason NoLines = new("no_lines");

    public TResult Match<TResult>(Func<TResult> onPlan10B51,
        Func<TResult> onTaxWithholding,
        Func<TResult> onExerciseCover,
        Func<TResult> onStatedNonDiscretionary,
        Func<TResult> onOpenMarket,
        Func<TResult> onExerciseAndSell,
        Func<TResult> onSoldAllVested,
        Func<TResult> onPartialVestSale,
        Func<TResult> onCoverAmbiguous,
        Func<TResult> onMixedAcquisitions,
        Func<TResult> onPriceDisputed,
        Func<TResult> onNoLines,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Plan10B51 => onPlan10B51(),
            _ when this == TaxWithholding => onTaxWithholding(),
            _ when this == ExerciseCover => onExerciseCover(),
            _ when this == StatedNonDiscretionary => onStatedNonDiscretionary(),
            _ when this == OpenMarket => onOpenMarket(),
            _ when this == ExerciseAndSell => onExerciseAndSell(),
            _ when this == SoldAllVested => onSoldAllVested(),
            _ when this == PartialVestSale => onPartialVestSale(),
            _ when this == CoverAmbiguous => onCoverAmbiguous(),
            _ when this == MixedAcquisitions => onMixedAcquisitions(),
            _ when this == PriceDisputed => onPriceDisputed(),
            _ when this == NoLines => onNoLines(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlan10B51,
        Action onTaxWithholding,
        Action onExerciseCover,
        Action onStatedNonDiscretionary,
        Action onOpenMarket,
        Action onExerciseAndSell,
        Action onSoldAllVested,
        Action onPartialVestSale,
        Action onCoverAmbiguous,
        Action onMixedAcquisitions,
        Action onPriceDisputed,
        Action onNoLines,
        Action<string> otherwise)
    {
        if (this == Plan10B51) onPlan10B51();
        else if (this == TaxWithholding) onTaxWithholding();
        else if (this == ExerciseCover) onExerciseCover();
        else if (this == StatedNonDiscretionary) onStatedNonDiscretionary();
        else if (this == OpenMarket) onOpenMarket();
        else if (this == ExerciseAndSell) onExerciseAndSell();
        else if (this == SoldAllVested) onSoldAllVested();
        else if (this == PartialVestSale) onPartialVestSale();
        else if (this == CoverAmbiguous) onCoverAmbiguous();
        else if (this == MixedAcquisitions) onMixedAcquisitions();
        else if (this == PriceDisputed) onPriceDisputed();
        else if (this == NoLines) onNoLines();
        else otherwise(Value);
    }
}
