using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModelCustomizationCustomModelDeploymentsRequestUpdateCustomModelDeployment
{
    /// <summary>
    /// ARN of the new custom model to deploy. This replaces the currently deployed model.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
