using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CapacityProviderConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the capacity provider to use for the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("capacityProviderArn")]
    public required string CapacityProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
