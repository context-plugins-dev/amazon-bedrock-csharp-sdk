using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UpdateAutomatedReasoningPolicyAnnotationsResponse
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
    /// The unique identifier of the build workflow.
    /// </summary>
    [JsonPropertyName("buildWorkflowId")]
    public required string BuildWorkflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new hash value representing the updated state of the annotations.
    /// </summary>
    [JsonPropertyName("annotationSetHash")]
    public required string AnnotationSetHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the annotations were updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
