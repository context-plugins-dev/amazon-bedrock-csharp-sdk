using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record BedrockAgentRerankingMetadataSelectiveModeConfiguration
{
    /// <summary>
    /// Specifies the metadata fields to include in the reranking process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldsToInclude")]
    public IReadOnlyList<BedrockAgentFieldForReranking>? FieldsToInclude { get; init; }

    /// <summary>
    /// Specifies the metadata fields to exclude from the reranking process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldsToExclude")]
    public IReadOnlyList<BedrockAgentFieldForReranking>? FieldsToExclude { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRerankingMetadataSelectiveModeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldsToInclude.ValueEquals(other.FieldsToInclude)
            && FieldsToExclude.ValueEquals(other.FieldsToExclude)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldsToInclude);
        hash.AddValue(FieldsToExclude);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
