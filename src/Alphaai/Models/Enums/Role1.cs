using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// The reporting company's side of the event: <c>acquirer</c>, <c>target</c> or <c>seller</c> in a deal (<c>seller</c> when it sells a business, assets or a stake of its own, since 2026-11-16), <c>customer</c> or <c>supplier</c> in a contract, <c>issuer</c> for its own securities and corporate actions. <c>null</c> when not established.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Role1>))]
public sealed class Role1 : OpenStringEnum<Role1>
{
    private Role1(string value) : base(value)
    {
    }

    public static readonly Role1 Issuer = new("issuer");

    public static readonly Role1 Acquirer = new("acquirer");

    public static readonly Role1 Target = new("target");

    public static readonly Role1 Seller = new("seller");

    public static readonly Role1 Customer = new("customer");

    public static readonly Role1 Supplier = new("supplier");

    public static readonly Role1 Other = new("other");

    public TResult Match<TResult>(Func<TResult> onIssuer,
        Func<TResult> onAcquirer,
        Func<TResult> onTarget,
        Func<TResult> onSeller,
        Func<TResult> onCustomer,
        Func<TResult> onSupplier,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Issuer => onIssuer(),
            _ when this == Acquirer => onAcquirer(),
            _ when this == Target => onTarget(),
            _ when this == Seller => onSeller(),
            _ when this == Customer => onCustomer(),
            _ when this == Supplier => onSupplier(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onIssuer,
        Action onAcquirer,
        Action onTarget,
        Action onSeller,
        Action onCustomer,
        Action onSupplier,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == Issuer) onIssuer();
        else if (this == Acquirer) onAcquirer();
        else if (this == Target) onTarget();
        else if (this == Seller) onSeller();
        else if (this == Customer) onCustomer();
        else if (this == Supplier) onSupplier();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
