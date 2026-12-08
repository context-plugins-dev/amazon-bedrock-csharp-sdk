using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.AdvancedPromptOptimizationJobs;

/// <summary>
/// The inputs of the CreateAdvancedPromptOptimizationJob operation.
/// </summary>
public sealed record CreateAdvancedPromptOptimizationJobRequest
{
    public AdvancedPromptOptimizationJobsRequest? Body { get; init; }
}
