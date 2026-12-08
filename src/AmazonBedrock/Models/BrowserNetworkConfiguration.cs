using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BrowserNetworkConfiguration
{
    /// <summary>
    /// The network mode for the browser. This field specifies how the browser connects to the network.
    /// </summary>
    [JsonPropertyName("networkMode")]
    public required NetworkMode NetworkMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfig")]
    public BedrockAgentcoreControlVpcConfig? VpcConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
