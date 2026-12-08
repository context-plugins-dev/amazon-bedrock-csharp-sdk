using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CreateProvisionedModelThroughputResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for this Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("provisionedModelArn")]
    public required string ProvisionedModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
