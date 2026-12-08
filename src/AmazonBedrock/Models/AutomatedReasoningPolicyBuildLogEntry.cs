using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyBuildLogEntry
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("annotation")]
    public required AutomatedReasoningPolicyAnnotation Annotation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the build step (e.g., SUCCESS, FAILED, IN_PROGRESS).
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAutomatedReasoningPolicyBuildLogEntry Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Detailed information about the specific build steps that were executed, including any sub-operations or transformations.
    /// </summary>
    [JsonPropertyName("buildSteps")]
    public required IReadOnlyList<AutomatedReasoningPolicyBuildStep> BuildSteps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyBuildLogEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Annotation.ValueEquals(other.Annotation)
            && Status.ValueEquals(other.Status)
            && BuildSteps.ValueEquals(other.BuildSteps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Annotation);
        hash.AddValue(Status);
        hash.AddValue(BuildSteps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
