using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status1>))]
public sealed class Status1 : OpenStringEnum<Status1>
{
    private Status1(string value) : base(value)
    {
    }

    public static readonly Status1 Healthy = new("healthy");

    public static readonly Status1 Unverified = new("unverified");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnverified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unverified => onUnverified(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnverified, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unverified) onUnverified();
        else otherwise(Value);
    }
}
