using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PromptAgentResource
{
    /// <summary>
    /// The ARN of the agent with which to use the prompt.
    /// </summary>
    [JsonPropertyName("agentIdentifier")]
    public required string AgentIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
