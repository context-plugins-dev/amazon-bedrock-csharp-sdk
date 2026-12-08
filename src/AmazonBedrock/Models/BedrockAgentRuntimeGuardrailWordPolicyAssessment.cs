using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeGuardrailWordPolicyAssessment
{
    /// <summary>
    /// The custom word details for words defined in the Guardrail filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customWords")]
    public IReadOnlyList<BedrockAgentRuntimeGuardrailCustomWord>? CustomWords { get; init; }

    /// <summary>
    /// The managed word lists for words defined in the Guardrail filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedWordLists")]
    public IReadOnlyList<BedrockAgentRuntimeGuardrailManagedWord>? ManagedWordLists { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeGuardrailWordPolicyAssessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomWords.ValueEquals(other.CustomWords)
            && ManagedWordLists.ValueEquals(other.ManagedWordLists)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomWords);
        hash.AddValue(ManagedWordLists);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
