using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailWordPolicy
{
    /// <summary>
    /// A list of words configured for the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("words")]
    public IReadOnlyList<GuardrailWord>? Words { get; init; }

    /// <summary>
    /// A list of managed words configured for the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedWordLists")]
    public IReadOnlyList<GuardrailManagedWords>? ManagedWordLists { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailWordPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Words.ValueEquals(other.Words)
            && ManagedWordLists.ValueEquals(other.ManagedWordLists)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Words);
        hash.AddValue(ManagedWordLists);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
