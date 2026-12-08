using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UpdateCustomModelDeploymentResponse
{
    /// <summary>
    /// ARN of the custom model deployment being updated.
    /// </summary>
    [JsonPropertyName("customModelDeploymentArn")]
    public required string CustomModelDeploymentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
