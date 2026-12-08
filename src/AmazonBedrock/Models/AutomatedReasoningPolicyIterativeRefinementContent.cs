using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyIterativeRefinementContent
{
    /// <summary>
    /// Source documents used for iterative policy refinement. These documents provide context for refining the policy definition.
    /// </summary>
    [JsonPropertyName("documents")]
    public required IReadOnlyList<AutomatedReasoningPolicyBuildWorkflowDocument> Documents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional feedback to guide the iterative refinement workflow. Provide specific instructions or constraints for policy refinement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feedback")]
    public string? Feedback { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyIterativeRefinementContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Documents.ValueEquals(other.Documents)
            && Feedback.ValueEquals(other.Feedback)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Documents);
        hash.AddValue(Feedback);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
