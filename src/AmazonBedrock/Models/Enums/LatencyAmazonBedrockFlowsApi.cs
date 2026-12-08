using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The latency optimization setting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LatencyAmazonBedrockFlowsApi>))]
public sealed class LatencyAmazonBedrockFlowsApi : OpenStringEnum<LatencyAmazonBedrockFlowsApi>
{
    private LatencyAmazonBedrockFlowsApi(string value) : base(value)
    {
    }

    public static readonly LatencyAmazonBedrockFlowsApi Standard = new("standard");

    public static readonly LatencyAmazonBedrockFlowsApi Optimized = new("optimized");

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
