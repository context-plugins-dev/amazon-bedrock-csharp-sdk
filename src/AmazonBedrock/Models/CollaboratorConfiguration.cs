using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CollaboratorConfiguration
{
    /// <summary>
    /// Name of the inline collaborator agent which must be the same name as specified for agentName.
    /// </summary>
    [JsonPropertyName("collaboratorName")]
    public required string CollaboratorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instructions that tell the inline collaborator agent what it should do and how it should interact with users.
    /// </summary>
    [JsonPropertyName("collaboratorInstruction")]
    public required string CollaboratorInstruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the inline collaborator agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentAliasArn")]
    public string? AgentAliasArn { get; init; }

    /// <summary>
    /// A relay conversation history for the inline collaborator agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relayConversationHistory")]
    public RelayConversationHistoryAmazonBedrockAgentsApi? RelayConversationHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
