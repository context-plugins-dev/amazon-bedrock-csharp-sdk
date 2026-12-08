using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EpisodicReflectionConfigurationInput
{
    /// <summary>
    /// This is a legacy parameter, use namespaceTemplates. The namespaces over which to create reflections. Can be less nested than episode namespaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaces")]
    public IReadOnlyList<string>? Namespaces { get; init; }

    /// <summary>
    /// The namespaceTemplates over which to create reflections. Can be less nested than episode namespaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceTemplates")]
    public IReadOnlyList<string>? NamespaceTemplates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryRecordSchema")]
    public MemoryRecordSchema? MemoryRecordSchema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EpisodicReflectionConfigurationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespaces.ValueEquals(other.Namespaces)
            && NamespaceTemplates.ValueEquals(other.NamespaceTemplates)
            && MemoryRecordSchema.ValueEquals(other.MemoryRecordSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Namespaces);
        hash.AddValue(NamespaceTemplates);
        hash.AddValue(MemoryRecordSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
