using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateVpcConfigurationResponse
{
    /// <summary>
    /// The unique identifier of the VPC configuration that was created.
    /// </summary>
    [JsonPropertyName("vpcConfigurationId")]
    public required string VpcConfigurationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the VPC configuration. Immediately after creation this is CREATING.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockVpcconfigurationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
