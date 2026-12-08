using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgentFlowNodeConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the alias of the agent to invoke.
    /// </summary>
    [JsonPropertyName("agentAliasArn")]
    public required string AgentAliasArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
