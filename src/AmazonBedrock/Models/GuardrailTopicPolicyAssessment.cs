using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailTopicPolicyAssessment
{
    /// <summary>
    /// The topics in the assessment.
    /// </summary>
    [JsonPropertyName("topics")]
    public required IReadOnlyList<BedrockRuntimeGuardrailTopic> Topics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailTopicPolicyAssessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Topics.ValueEquals(other.Topics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Topics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
