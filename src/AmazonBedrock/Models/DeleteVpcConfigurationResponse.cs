using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteVpcConfigurationResponse
{
    /// <summary>
    /// The unique identifier of the VPC configuration being deleted.
    /// </summary>
    [JsonPropertyName("vpcConfigurationId")]
    public required string VpcConfigurationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the VPC configuration. Immediately after a delete request this is DELETING.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteVpcConfigurationResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
