using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailWordPolicyAssessment
{
    /// <summary>
    /// Custom words in the assessment.
    /// </summary>
    [JsonPropertyName("customWords")]
    public required IReadOnlyList<GuardrailCustomWord> CustomWords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Managed word lists in the assessment.
    /// </summary>
    [JsonPropertyName("managedWordLists")]
    public required IReadOnlyList<GuardrailManagedWord> ManagedWordLists
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailWordPolicyAssessment? other)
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
