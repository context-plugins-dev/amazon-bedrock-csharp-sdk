using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UserPreferenceMemoryStrategyInput
{
    /// <summary>
    /// The name of the user preference memory strategy.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the user preference memory strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// This is a legacy parameter, use namespaceTemplates. The namespaces associated with the user preference memory strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaces")]
    public IReadOnlyList<string>? Namespaces { get; init; }

    /// <summary>
    /// The namespaceTemplates associated with the user preference memory strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceTemplates")]
    public IReadOnlyList<string>? NamespaceTemplates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryRecordSchema")]
    public MemoryRecordSchema? MemoryRecordSchema { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordExpirySpecification")]
    public BedrockAgentcoreControlRecordExpirySpecification? RecordExpirySpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserPreferenceMemoryStrategyInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Namespaces.ValueEquals(other.Namespaces)
            && NamespaceTemplates.ValueEquals(other.NamespaceTemplates)
            && MemoryRecordSchema.ValueEquals(other.MemoryRecordSchema)
            && RecordExpirySpecification.ValueEquals(other.RecordExpirySpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Namespaces);
        hash.AddValue(NamespaceTemplates);
        hash.AddValue(MemoryRecordSchema);
        hash.AddValue(RecordExpirySpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
