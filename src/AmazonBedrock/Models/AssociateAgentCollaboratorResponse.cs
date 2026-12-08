using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AssociateAgentCollaboratorResponse
{
    [JsonPropertyName("agentCollaborator")]
    public required AgentCollaborator AgentCollaborator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
