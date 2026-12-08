using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentRuntimeVersionSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeArn")]
    public required string AgentRuntimeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the agent runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeVersion")]
    public required string AgentRuntimeVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the agent runtime version.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
