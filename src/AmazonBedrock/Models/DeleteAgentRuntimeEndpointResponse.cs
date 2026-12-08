using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteAgentRuntimeEndpointResponse
{
    /// <summary>
    /// The current status of the AgentCore Runtime endpoint deletion.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteAgentRuntimeEndpointResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the AgentCore Runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentRuntimeId")]
    public string? AgentRuntimeId { get; init; }

    /// <summary>
    /// The name of the AgentCore Runtime endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpointName")]
    public string? EndpointName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
