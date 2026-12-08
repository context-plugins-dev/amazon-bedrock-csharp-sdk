using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyBuildWorkflowRepairContent
{
    /// <summary>
    /// Specific annotations or modifications to apply during the policy repair process, such as rule corrections or variable updates.
    /// </summary>
    [JsonPropertyName("annotations")]
    public required IReadOnlyList<AutomatedReasoningPolicyAnnotation> Annotations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyBuildWorkflowRepairContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Annotations.ValueEquals(other.Annotations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Annotations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
