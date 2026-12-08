using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record BedrockAgentRuntimeRerankingMetadataSelectiveModeConfiguration
{
    /// <summary>
    /// An array of objects, each of which specifies a metadata field to include in consideration when reranking. The remaining metadata fields are ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldsToInclude")]
    public IReadOnlyList<BedrockAgentRuntimeFieldForReranking>? FieldsToInclude { get; init; }

    /// <summary>
    /// An array of objects, each of which specifies a metadata field to exclude from consideration when reranking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldsToExclude")]
    public IReadOnlyList<BedrockAgentRuntimeFieldForReranking>? FieldsToExclude { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeRerankingMetadataSelectiveModeConfiguration? other)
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
