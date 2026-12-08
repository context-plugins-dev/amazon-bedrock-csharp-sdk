using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyScenarios
{
    /// <summary>
    /// Represents a collection of generated policy scenarios.
    /// </summary>
    [JsonPropertyName("policyScenarios")]
    public required IReadOnlyList<AutomatedReasoningPolicyScenario> PolicyScenarios
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyScenarios? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyScenarios.ValueEquals(other.PolicyScenarios)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyScenarios);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
