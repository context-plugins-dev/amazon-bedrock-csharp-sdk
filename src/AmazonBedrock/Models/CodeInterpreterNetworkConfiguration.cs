using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CodeInterpreterNetworkConfiguration
{
    /// <summary>
    /// The network mode for the code interpreter. This field specifies how the code interpreter connects to the network.
    /// </summary>
    [JsonPropertyName("networkMode")]
    public required NetworkModeAmazonBedrockCodeInterpretersApi NetworkMode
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
