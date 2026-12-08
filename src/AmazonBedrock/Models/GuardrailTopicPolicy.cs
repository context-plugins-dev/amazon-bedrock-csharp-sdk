using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailTopicPolicy
{
    /// <summary>
    /// A list of policies related to topics that the guardrail should deny.
    /// </summary>
    [JsonPropertyName("topics")]
    public required IReadOnlyList<GuardrailTopic> Topics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tier")]
    public GuardrailTopicsTier? Tier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailTopicPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Topics.ValueEquals(other.Topics)
            && Tier.ValueEquals(other.Tier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Topics);
        hash.AddValue(Tier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
