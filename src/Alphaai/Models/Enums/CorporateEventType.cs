using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// What a document is about, first of all. One type per row; other events the same document reports are in <c>event.also</c>. <c>earnings</c> — a results release (its numbers are in the <c>earnings</c> block of the article, not here); <c>earnings_date</c> — the date of an upcoming report or call; <c>guidance_update</c> — an outlook raised, lowered, reaffirmed, withdrawn or initiated; <c>exec_change</c> — an officer or director appointed or leaving; <c>m_and_a</c> — an acquisition, merger or divestiture; <c>offering</c> — a sale of shares, units, warrants or convertible notes (dilution); <c>debt_financing</c> — a loan, credit facility or non-convertible notes; <c>dividend</c>; <c>buyback</c>; <c>contract_award</c> — a customer contract, order, licence or supply agreement; <c>stock_split</c> (forward or reverse); <c>listing_notice</c> — an exchange deficiency notice, regained compliance, delisting or transfer; <c>shareholder_vote</c> — results of a shareholder meeting; <c>bankruptcy</c>; <c>restructuring</c> — layoffs or an exit plan with charges; <c>clinical_regulatory</c> — trial data or a regulator's decision on a product; <c>other</c> — none of the above.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CorporateEventType>))]
public sealed class CorporateEventType : OpenStringEnum<CorporateEventType>
{
    private CorporateEventType(string value) : base(value)
    {
    }

    public static readonly CorporateEventType Earnings = new("earnings");

    public static readonly CorporateEventType EarningsDate = new("earnings_date");

    public static readonly CorporateEventType ExecChange = new("exec_change");

    public static readonly CorporateEventType MAndA = new("m_and_a");

    public static readonly CorporateEventType Offering = new("offering");

    public static readonly CorporateEventType DebtFinancing = new("debt_financing");

    public static readonly CorporateEventType Dividend = new("dividend");

    public static readonly CorporateEventType Buyback = new("buyback");

    public static readonly CorporateEventType ContractAward = new("contract_award");

    public static readonly CorporateEventType GuidanceUpdate = new("guidance_update");

    public static readonly CorporateEventType StockSplit = new("stock_split");

    public static readonly CorporateEventType ListingNotice = new("listing_notice");

    public static readonly CorporateEventType ShareholderVote = new("shareholder_vote");

    public static readonly CorporateEventType Bankruptcy = new("bankruptcy");

    public static readonly CorporateEventType Restructuring = new("restructuring");

    public static readonly CorporateEventType ClinicalRegulatory = new("clinical_regulatory");

    public static readonly CorporateEventType Other = new("other");

    public TResult Match<TResult>(Func<TResult> onEarnings,
        Func<TResult> onEarningsDate,
        Func<TResult> onExecChange,
        Func<TResult> onMAndA,
        Func<TResult> onOffering,
        Func<TResult> onDebtFinancing,
        Func<TResult> onDividend,
        Func<TResult> onBuyback,
        Func<TResult> onContractAward,
        Func<TResult> onGuidanceUpdate,
        Func<TResult> onStockSplit,
        Func<TResult> onListingNotice,
        Func<TResult> onShareholderVote,
        Func<TResult> onBankruptcy,
        Func<TResult> onRestructuring,
        Func<TResult> onClinicalRegulatory,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Earnings => onEarnings(),
            _ when this == EarningsDate => onEarningsDate(),
            _ when this == ExecChange => onExecChange(),
            _ when this == MAndA => onMAndA(),
            _ when this == Offering => onOffering(),
            _ when this == DebtFinancing => onDebtFinancing(),
            _ when this == Dividend => onDividend(),
            _ when this == Buyback => onBuyback(),
            _ when this == ContractAward => onContractAward(),
            _ when this == GuidanceUpdate => onGuidanceUpdate(),
            _ when this == StockSplit => onStockSplit(),
            _ when this == ListingNotice => onListingNotice(),
            _ when this == ShareholderVote => onShareholderVote(),
            _ when this == Bankruptcy => onBankruptcy(),
            _ when this == Restructuring => onRestructuring(),
            _ when this == ClinicalRegulatory => onClinicalRegulatory(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onEarnings,
        Action onEarningsDate,
        Action onExecChange,
        Action onMAndA,
        Action onOffering,
        Action onDebtFinancing,
        Action onDividend,
        Action onBuyback,
        Action onContractAward,
        Action onGuidanceUpdate,
        Action onStockSplit,
        Action onListingNotice,
        Action onShareholderVote,
        Action onBankruptcy,
        Action onRestructuring,
        Action onClinicalRegulatory,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == Earnings) onEarnings();
        else if (this == EarningsDate) onEarningsDate();
        else if (this == ExecChange) onExecChange();
        else if (this == MAndA) onMAndA();
        else if (this == Offering) onOffering();
        else if (this == DebtFinancing) onDebtFinancing();
        else if (this == Dividend) onDividend();
        else if (this == Buyback) onBuyback();
        else if (this == ContractAward) onContractAward();
        else if (this == GuidanceUpdate) onGuidanceUpdate();
        else if (this == StockSplit) onStockSplit();
        else if (this == ListingNotice) onListingNotice();
        else if (this == ShareholderVote) onShareholderVote();
        else if (this == Bankruptcy) onBankruptcy();
        else if (this == Restructuring) onRestructuring();
        else if (this == ClinicalRegulatory) onClinicalRegulatory();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
