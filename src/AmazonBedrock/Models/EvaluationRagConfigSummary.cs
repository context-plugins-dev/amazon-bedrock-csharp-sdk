using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationRagConfigSummary
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the Knowledge Base resources used for a Knowledge Base evaluation job where Amazon Bedrock invokes the Knowledge Base for you.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockKnowledgeBaseIdentifiers")]
    public IReadOnlyList<string>? BedrockKnowledgeBaseIdentifiers { get; init; }

    /// <summary>
    /// A label that identifies the RAG sources used for a Knowledge Base evaluation job where you provide your own inference response data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("precomputedRagSourceIdentifiers")]
    public IReadOnlyList<string>? PrecomputedRagSourceIdentifiers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationRagConfigSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BedrockKnowledgeBaseIdentifiers.ValueEquals(other.BedrockKnowledgeBaseIdentifiers)
            && PrecomputedRagSourceIdentifiers.ValueEquals(other.PrecomputedRagSourceIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BedrockKnowledgeBaseIdentifiers);
        hash.AddValue(PrecomputedRagSourceIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
