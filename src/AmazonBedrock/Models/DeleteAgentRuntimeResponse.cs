using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteAgentRuntimeResponse
{
    /// <summary>
    /// The current status of the AgentCore Runtime deletion.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteAgentRuntimeResponse Status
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
    /// The version of the AgentCore Runtime that was deleted. This value is present only when you delete a single version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentRuntimeVersion")]
    public string? AgentRuntimeVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
