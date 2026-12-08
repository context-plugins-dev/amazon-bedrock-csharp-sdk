using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.AdvancedPromptOptimizationJobs;

/// <summary>
/// The inputs of the BatchDeleteAdvancedPromptOptimizationJob operation.
/// </summary>
public sealed record BatchDeleteAdvancedPromptOptimizationJobRequest
{
    public AdvancedPromptOptimizationJobBatchDeleteRequest? Body { get; init; }
}
