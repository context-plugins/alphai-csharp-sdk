using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>recent</c> (default) — newest <c>known_at</c> first; <c>buyers</c> — most independent buyers first, ties by value; <c>value</c> — largest <c>total_usd</c> first, unknown totals last. Cursors are sort-specific.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sort3GetApiNewsInsiderClusters>))]
public sealed class Sort3GetApiNewsInsiderClusters : OpenStringEnum<Sort3GetApiNewsInsiderClusters>
{
    private Sort3GetApiNewsInsiderClusters(string value) : base(value)
    {
    }

    public static readonly Sort3GetApiNewsInsiderClusters Recent = new("recent");

    public static readonly Sort3GetApiNewsInsiderClusters Buyers = new("buyers");

    public static readonly Sort3GetApiNewsInsiderClusters ValueMember = new("value");

    public TResult Match<TResult>(Func<TResult> onRecent,
        Func<TResult> onBuyers,
        Func<TResult> onValueMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Recent => onRecent(),
            _ when this == Buyers => onBuyers(),
            _ when this == ValueMember => onValueMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecent, Action onBuyers, Action onValueMember, Action<string> otherwise)
    {
        if (this == Recent) onRecent();
        else if (this == Buyers) onBuyers();
        else if (this == ValueMember) onValueMember();
        else otherwise(Value);
    }
}
