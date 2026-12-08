using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to use the latency-optimized or standard version of a model or inference profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LatencyAmazonBedrockEvaluationJobsApi>))]
public sealed class LatencyAmazonBedrockEvaluationJobsApi : OpenStringEnum<LatencyAmazonBedrockEvaluationJobsApi>
{
    private LatencyAmazonBedrockEvaluationJobsApi(string value) : base(value)
    {
    }

    public static readonly LatencyAmazonBedrockEvaluationJobsApi Standard = new("standard");

    public static readonly LatencyAmazonBedrockEvaluationJobsApi Optimized = new("optimized");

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
