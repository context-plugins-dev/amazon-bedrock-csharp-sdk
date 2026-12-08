using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailWordPolicyConfig
{
    /// <summary>
    /// A list of words to configure for the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wordsConfig")]
    public IReadOnlyList<GuardrailWordConfig>? WordsConfig { get; init; }

    /// <summary>
    /// A list of managed words to configure for the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedWordListsConfig")]
    public IReadOnlyList<GuardrailManagedWordsConfig>? ManagedWordListsConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailWordPolicyConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WordsConfig.ValueEquals(other.WordsConfig)
            && ManagedWordListsConfig.ValueEquals(other.ManagedWordListsConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WordsConfig);
        hash.AddValue(ManagedWordListsConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
