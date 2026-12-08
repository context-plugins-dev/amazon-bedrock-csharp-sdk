using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Optional TTL duration for cache entries. When specified, enables extended TTL caching with the specified duration. When omitted, uses type value for caching behavior.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TtlCachePointBlock>))]
public sealed class TtlCachePointBlock : OpenStringEnum<TtlCachePointBlock>
{
    private TtlCachePointBlock(string value) : base(value)
    {
    }

    public static readonly TtlCachePointBlock _5M = new("5m");

    public static readonly TtlCachePointBlock _1H = new("1h");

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
