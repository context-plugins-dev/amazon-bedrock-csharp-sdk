using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse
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
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buildWorkflowAssets")]
    public AutomatedReasoningPolicyBuildResultAssets? BuildWorkflowAssets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
