using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdateAgentRuntimeResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the updated AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeArn")]
    public required string AgentRuntimeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the updated AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeId")]
    public required string AgentRuntimeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadIdentityDetails")]
    public WorkloadIdentityDetails? WorkloadIdentityDetails { get; init; }

    /// <summary>
    /// The version of the updated AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeVersion")]
    public required string AgentRuntimeVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the AgentCore Runtime was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the AgentCore Runtime was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    /// <summary>
    /// The current status of the updated AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdateAgentRuntimeResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
