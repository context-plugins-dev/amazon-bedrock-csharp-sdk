using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record StartAutomatedReasoningPolicyBuildWorkflowResponse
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
    /// The unique identifier of the newly started build workflow. Use this ID to track the workflow's progress and retrieve its results.
    /// </summary>
    [JsonPropertyName("buildWorkflowId")]
    public required string BuildWorkflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
