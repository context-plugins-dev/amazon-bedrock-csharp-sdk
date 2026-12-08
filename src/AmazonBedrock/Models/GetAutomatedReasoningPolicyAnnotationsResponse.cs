using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetAutomatedReasoningPolicyAnnotationsResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy.
    /// </summary>
    [JsonPropertyName("policyArn")]
    public required string PolicyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Automated Reasoning policy.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the build workflow.
    /// </summary>
    [JsonPropertyName("buildWorkflowId")]
    public required string BuildWorkflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current set of annotations containing rules, variables, and types extracted from the source documents. These can be modified before finalizing the policy.
    /// </summary>
    [JsonPropertyName("annotations")]
    public required IReadOnlyList<AutomatedReasoningPolicyAnnotation> Annotations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A hash value representing the current state of the annotations. This is used for optimistic concurrency control when updating annotations.
    /// </summary>
    [JsonPropertyName("annotationSetHash")]
    public required string AnnotationSetHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the annotations were last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAutomatedReasoningPolicyAnnotationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyArn.ValueEquals(other.PolicyArn)
            && Name.ValueEquals(other.Name)
            && BuildWorkflowId.ValueEquals(other.BuildWorkflowId)
            && Annotations.ValueEquals(other.Annotations)
            && AnnotationSetHash.ValueEquals(other.AnnotationSetHash)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyArn);
        hash.AddValue(Name);
        hash.AddValue(BuildWorkflowId);
        hash.AddValue(Annotations);
        hash.AddValue(AnnotationSetHash);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
