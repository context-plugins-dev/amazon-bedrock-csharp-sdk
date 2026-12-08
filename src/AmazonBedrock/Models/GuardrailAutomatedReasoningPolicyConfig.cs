using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningPolicyConfig
{
    /// <summary>
    /// The list of Automated Reasoning policy ARNs to include in the guardrail configuration.
    /// </summary>
    [JsonPropertyName("policies")]
    public required IReadOnlyList<string> Policies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The confidence threshold for triggering guardrail actions based on Automated Reasoning policy violations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidenceThreshold")]
    public double? ConfidenceThreshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningPolicyConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Policies.ValueEquals(other.Policies)
            && ConfidenceThreshold.ValueEquals(other.ConfidenceThreshold)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Policies);
        hash.AddValue(ConfidenceThreshold);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
