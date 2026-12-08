using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CitationEvent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citation")]
    public BedrockAgentRuntimeCitation? Citation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedResponsePart")]
    public GeneratedResponsePart? GeneratedResponsePart { get; init; }

    /// <summary>
    /// The retrieved references of the citation event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievedReferences")]
    public IReadOnlyList<RetrievedReference>? RetrievedReferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CitationEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Citation.ValueEquals(other.Citation)
            && GeneratedResponsePart.ValueEquals(other.GeneratedResponsePart)
            && RetrievedReferences.ValueEquals(other.RetrievedReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Citation);
        hash.AddValue(GeneratedResponsePart);
        hash.AddValue(RetrievedReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
