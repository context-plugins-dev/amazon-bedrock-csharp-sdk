using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeImplicitFilterConfiguration
{
    /// <summary>
    /// Metadata that can be used in a filter.
    /// </summary>
    [JsonPropertyName("metadataAttributes")]
    public required IReadOnlyList<BedrockAgentRuntimeMetadataAttributeSchema> MetadataAttributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model that generates the filter.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeImplicitFilterConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetadataAttributes.ValueEquals(other.MetadataAttributes)
            && ModelArn.ValueEquals(other.ModelArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetadataAttributes);
        hash.AddValue(ModelArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
