using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentsAgentversionsKnowledgebasesRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base to associate with the agent.
    /// </summary>
    [JsonPropertyName("knowledgeBaseId")]
    public required string KnowledgeBaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of what the agent should use the knowledge base for.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to use the knowledge base or not when sending an InvokeAgent request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeBaseState")]
    public KnowledgeBaseState? KnowledgeBaseState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
