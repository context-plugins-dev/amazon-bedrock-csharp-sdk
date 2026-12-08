using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PrepareAgentResponse
{
    /// <summary>
    /// The unique identifier of the agent for which the DRAFT version was created.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the DRAFT version and whether it is ready for use.
    /// </summary>
    [JsonPropertyName("agentStatus")]
    public required AgentStatusPrepareAgentResponse AgentStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the agent.
    /// </summary>
    [JsonPropertyName("agentVersion")]
    public required string AgentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the DRAFT version of the agent was last prepared.
    /// </summary>
    [JsonPropertyName("preparedAt")]
    public required DateTimeOffset PreparedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
