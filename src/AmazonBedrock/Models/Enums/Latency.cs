using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// To use a latency-optimized version of the model, set to optimized.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Latency>))]
public sealed class Latency : OpenStringEnum<Latency>
{
    private Latency(string value) : base(value)
    {
    }

    public static readonly Latency Standard = new("standard");

    public static readonly Latency Optimized = new("optimized");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Optimized => onOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onOptimized, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Optimized) onOptimized();
        else otherwise(Value);
    }
}
