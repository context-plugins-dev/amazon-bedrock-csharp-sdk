using AmazonBedrock.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the StartAutomatedReasoningPolicyBuildWorkflow operation.
/// </summary>
public sealed record StartAutomatedReasoningPolicyBuildWorkflowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy for which to start the build workflow.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The type of build workflow to start (e.g., DOCUMENT_INGESTION for processing new documents, POLICY_REPAIR for fixing existing policies).
    /// </summary>
    public required BuildWorkflowTypeAmazonBedrockOperationsApi BuildWorkflowType { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than once. If this token matches a previous request, Amazon Bedrock ignores the request but doesn't return an error.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public AutomatedReasoningPolicyBuildWorkflowSource? Body { get; init; }
}
