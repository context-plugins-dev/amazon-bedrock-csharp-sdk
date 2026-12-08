using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdateAgentRuntimeEndpointResponse
{
    /// <summary>
    /// The currently deployed version of the AgentCore Runtime on the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("liveVersion")]
    public string? LiveVersion { get; init; }

    /// <summary>
    /// The target version of the AgentCore Runtime for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersion")]
    public string? TargetVersion { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the AgentCore Runtime endpoint.
    /// </summary>
    [JsonPropertyName("agentRuntimeEndpointArn")]
    public required string AgentRuntimeEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeArn")]
    public required string AgentRuntimeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the updated AgentCore Runtime endpoint.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdateAgentRuntimeEndpointResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the AgentCore Runtime endpoint was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the AgentCore Runtime endpoint was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
