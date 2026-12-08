using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentsAgentversionsAgentcollaboratorsCollaboratorIdRequest
{
    [JsonPropertyName("agentDescriptor")]
    public required AgentDescriptor AgentDescriptor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The collaborator's name.
    /// </summary>
    [JsonPropertyName("collaboratorName")]
    public required string CollaboratorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instruction for the collaborator.
    /// </summary>
    [JsonPropertyName("collaborationInstruction")]
    public required string CollaborationInstruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A relay conversation history for the collaborator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relayConversationHistory")]
    public RelayConversationHistoryVariantSmgolq? RelayConversationHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
