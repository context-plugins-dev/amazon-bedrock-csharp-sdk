using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveStreamRequest
{
    /// <summary>
    /// The list of messages for the agentic retrieval conversation.
    /// </summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<AgenticRetrieveMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of retrievers to use for agentic retrieval.
    /// </summary>
    [JsonPropertyName("retrievers")]
    public required IReadOnlyList<AgenticRetriever> Retrievers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("agenticRetrieveConfiguration")]
    public required AgenticRetrieveConfiguration AgenticRetrieveConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyConfiguration")]
    public AgenticRetrievePolicyConfiguration? PolicyConfiguration { get; init; }

    /// <summary>
    /// Opaque continuation token for paginated results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userContext")]
    public UserContext? UserContext { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryConfiguration")]
    public AgenticRetrieveMemoryConfiguration? MemoryConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievalInstructionConfiguration")]
    public AgenticRetrieveInstructionConfiguration? RetrievalInstructionConfiguration { get; init; }

    /// <summary>
    /// Whether to generate a response based on the retrieved results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generateResponse")]
    public bool? GenerateResponse { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgenticRetrieveStreamRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Messages.ValueEquals(other.Messages)
            && Retrievers.ValueEquals(other.Retrievers)
            && AgenticRetrieveConfiguration.ValueEquals(other.AgenticRetrieveConfiguration)
            && PolicyConfiguration.ValueEquals(other.PolicyConfiguration)
            && NextToken.ValueEquals(other.NextToken)
            && UserContext.ValueEquals(other.UserContext)
            && MemoryConfiguration.ValueEquals(other.MemoryConfiguration)
            && RetrievalInstructionConfiguration.ValueEquals(other.RetrievalInstructionConfiguration)
            && GenerateResponse.ValueEquals(other.GenerateResponse)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Messages);
        hash.AddValue(Retrievers);
        hash.AddValue(AgenticRetrieveConfiguration);
        hash.AddValue(PolicyConfiguration);
        hash.AddValue(NextToken);
        hash.AddValue(UserContext);
        hash.AddValue(MemoryConfiguration);
        hash.AddValue(RetrievalInstructionConfiguration);
        hash.AddValue(GenerateResponse);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
