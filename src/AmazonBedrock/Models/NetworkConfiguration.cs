using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record NetworkConfiguration
{
    /// <summary>
    /// The network mode for the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("networkMode")]
    public required NetworkModeAmazonBedrockHarnessesApi NetworkMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkModeConfig")]
    public BedrockAgentcoreControlVpcConfig? NetworkModeConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
