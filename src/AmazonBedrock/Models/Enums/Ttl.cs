using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// TTL duration for these cached tokens
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Ttl>))]
public sealed class Ttl : OpenStringEnum<Ttl>
{
    private Ttl(string value) : base(value)
    {
    }

    public static readonly Ttl _5M = new("5m");

    public static readonly Ttl _1H = new("1h");

    public TResult Match<TResult>(Func<TResult> on_5M, Func<TResult> on_1H, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _5M => on_5M(),
            _ when this == _1H => on_1H(),
            _ => otherwise(Value)
        };

    public void Match(Action on_5M, Action on_1H, Action<string> otherwise)
    {
        if (this == _5M) on_5M();
        else if (this == _1H) on_1H();
        else otherwise(Value);
    }
}
