using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeCitation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedResponsePart")]
    public GeneratedResponsePart? GeneratedResponsePart { get; init; }

    /// <summary>
    /// Contains metadata about the sources cited for the generated response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievedReferences")]
    public IReadOnlyList<RetrievedReference>? RetrievedReferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeCitation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GeneratedResponsePart.ValueEquals(other.GeneratedResponsePart)
            && RetrievedReferences.ValueEquals(other.RetrievedReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GeneratedResponsePart);
        hash.AddValue(RetrievedReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
