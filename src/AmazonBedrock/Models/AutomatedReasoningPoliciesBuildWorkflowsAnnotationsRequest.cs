using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPoliciesBuildWorkflowsAnnotationsRequest
{
    /// <summary>
    /// The updated annotations containing modified rules, variables, and types for the policy.
    /// </summary>
    [JsonPropertyName("annotations")]
    public required IReadOnlyList<AutomatedReasoningPolicyAnnotation> Annotations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The hash value of the annotation set that you're updating. This is used for optimistic concurrency control to prevent conflicting updates.
    /// </summary>
    [JsonPropertyName("lastUpdatedAnnotationSetHash")]
    public required string LastUpdatedAnnotationSetHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPoliciesBuildWorkflowsAnnotationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Annotations.ValueEquals(other.Annotations)
            && LastUpdatedAnnotationSetHash.ValueEquals(other.LastUpdatedAnnotationSetHash)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Annotations);
        hash.AddValue(LastUpdatedAnnotationSetHash);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
