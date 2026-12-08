using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetAutomatedReasoningPolicyBuildWorkflowResponse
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
    /// The current status of the build workflow (e.g., RUNNING, COMPLETED, FAILED, CANCELLED).
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockBuildWorkflowsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of build workflow being executed (e.g., DOCUMENT_INGESTION, POLICY_REPAIR).
    /// </summary>
    [JsonPropertyName("buildWorkflowType")]
    public required BuildWorkflowTypeGetAutomatedReasoningPolicyBuildWorkflowResponse BuildWorkflowType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the source document used in the build workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentName")]
    public string? DocumentName { get; init; }

    /// <summary>
    /// The content type of the source document (e.g., text/plain, application/pdf).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentContentType")]
    public DocumentContentType? DocumentContentType { get; init; }

    /// <summary>
    /// A detailed description of the document's content and how it should be used in the policy generation process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentDescription")]
    public string? DocumentDescription { get; init; }

    /// <summary>
    /// The timestamp when the build workflow was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the build workflow was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
