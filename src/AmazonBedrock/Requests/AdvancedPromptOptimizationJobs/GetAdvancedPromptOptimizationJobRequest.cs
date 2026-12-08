namespace AmazonBedrock.Requests.AdvancedPromptOptimizationJobs;

/// <summary>
/// The inputs of the GetAdvancedPromptOptimizationJob operation.
/// </summary>
public sealed record GetAdvancedPromptOptimizationJobRequest
{
    /// <summary>
    /// The ARN or ID of the advanced prompt optimization job.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
