using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningPolicyAssessment
{
    /// <summary>
    /// List of logical validation results produced by evaluating the input content against automated reasoning policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findings")]
    public IReadOnlyList<GuardrailAutomatedReasoningFinding>? Findings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailAutomatedReasoningPolicyAssessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Findings.ValueEquals(other.Findings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Findings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
