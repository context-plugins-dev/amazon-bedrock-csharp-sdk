using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailTopicPolicyConfig
{
    /// <summary>
    /// A list of policies related to topics that the guardrail should deny.
    /// </summary>
    [JsonPropertyName("topicsConfig")]
    public required IReadOnlyList<GuardrailTopicConfig> TopicsConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tierConfig")]
    public GuardrailTopicsTierConfig? TierConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailTopicPolicyConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TopicsConfig.ValueEquals(other.TopicsConfig)
            && TierConfig.ValueEquals(other.TierConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TopicsConfig);
        hash.AddValue(TierConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
