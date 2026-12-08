using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EpisodicOverrideReflectionConfigurationInput
{
    /// <summary>
    /// The text to append to the prompt for reflection step of the episodic memory strategy.
    /// </summary>
    [JsonPropertyName("appendToPrompt")]
    public required string AppendToPrompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model ID to use for the reflection step of the episodic memory strategy.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This is a legacy parameter, use namespaceTemplates. The namespaces to use for episodic reflection. Can be less nested than the episodic namespaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaces")]
    public IReadOnlyList<string>? Namespaces { get; init; }

    /// <summary>
    /// The namespaceTemplates to use for episodic reflection. Can be less nested than the episodic namespaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceTemplates")]
    public IReadOnlyList<string>? NamespaceTemplates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryRecordSchema")]
    public MemoryRecordSchema? MemoryRecordSchema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EpisodicOverrideReflectionConfigurationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppendToPrompt.ValueEquals(other.AppendToPrompt)
            && ModelId.ValueEquals(other.ModelId)
            && Namespaces.ValueEquals(other.Namespaces)
            && NamespaceTemplates.ValueEquals(other.NamespaceTemplates)
            && MemoryRecordSchema.ValueEquals(other.MemoryRecordSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppendToPrompt);
        hash.AddValue(ModelId);
        hash.AddValue(Namespaces);
        hash.AddValue(NamespaceTemplates);
        hash.AddValue(MemoryRecordSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
