using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteAgentAliasResponse
{
    /// <summary>
    /// The unique identifier of the agent that the alias belongs to.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the alias that was deleted.
    /// </summary>
    [JsonPropertyName("agentAliasId")]
    public required string AgentAliasId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the alias.
    /// </summary>
    [JsonPropertyName("agentAliasStatus")]
    public required AgentAliasStatusVariantZxoumc AgentAliasStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
