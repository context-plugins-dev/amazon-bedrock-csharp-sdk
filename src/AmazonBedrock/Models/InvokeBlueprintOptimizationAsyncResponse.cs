using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvokeBlueprintOptimizationAsyncResponse
{
    /// <summary>
    /// ARN of the blueprint optimization job
    /// </summary>
    [JsonPropertyName("invocationArn")]
    public required string InvocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
