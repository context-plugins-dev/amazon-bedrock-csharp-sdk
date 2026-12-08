using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateAgentRuntimeEndpointResponse
{
    /// <summary>
    /// The target version of the AgentCore Runtime for the endpoint.
    /// </summary>
    [JsonPropertyName("targetVersion")]
    public required string TargetVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    /// <summary>
    /// The current status of the AgentCore Runtime endpoint.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantSefglx Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the AgentCore Runtime endpoint was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
