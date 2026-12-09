using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// <c>sec_form8k</c> for a US filer's item 2.02, <c>sec_form6k</c> for a foreign private issuer's earnings release.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType1>))]
public sealed class SourceType1 : OpenStringEnum<SourceType1>
{
    private SourceType1(string value) : base(value)
    {
    }

    public static readonly SourceType1 SecForm8K = new("sec_form8k");

    public static readonly SourceType1 SecForm6K = new("sec_form6k");

    public TResult Match<TResult>(Func<TResult> onSecForm8K,
        Func<TResult> onSecForm6K,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SecForm8K => onSecForm8K(),
            _ when this == SecForm6K => onSecForm6K(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecForm8K, Action onSecForm6K, Action<string> otherwise)
    {
        if (this == SecForm8K) onSecForm8K();
        else if (this == SecForm6K) onSecForm6K();
        else otherwise(Value);
    }
}
