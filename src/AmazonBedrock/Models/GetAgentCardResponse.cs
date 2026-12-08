using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetAgentCardResponse
{
    /// <summary>
    /// The ID of the session associated with the AgentCore Runtime agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeSessionId")]
    public string? RuntimeSessionId { get; init; }

    /// <summary>
    /// An agent card document that contains metadata and capabilities for an AgentCore Runtime agent.
    /// </summary>
    [JsonPropertyName("agentCard")]
    public required IReadOnlyDictionary<string, JsonElement> AgentCard
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The status code of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public int? StatusCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAgentCardResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuntimeSessionId.ValueEquals(other.RuntimeSessionId)
            && AgentCard.ValueEquals(other.AgentCard)
            && StatusCode.ValueEquals(other.StatusCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuntimeSessionId);
        hash.AddValue(AgentCard);
        hash.AddValue(StatusCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
