using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Direct or indirect holding pool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OwnershipForm1>))]
public sealed class OwnershipForm1 : OpenStringEnum<OwnershipForm1>
{
    private OwnershipForm1(string value) : base(value)
    {
    }

    public static readonly OwnershipForm1 D = new("D");

    public static readonly OwnershipForm1 I = new("I");

    public TResult Match<TResult>(Func<TResult> onD, Func<TResult> onI, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == D => onD(),
            _ when this == I => onI(),
            _ => otherwise(Value)
        };

    public void Match(Action onD, Action onI, Action<string> otherwise)
    {
        if (this == D) onD();
        else if (this == I) onI();
        else otherwise(Value);
    }
}
