namespace AmazonBedrock.Requests.Stop;

/// <summary>
/// The inputs of the StopAdvancedPromptOptimizationJob operation.
/// </summary>
public sealed record StopAdvancedPromptOptimizationJobRequest
{
    /// <summary>
    /// The ARN or ID of the advanced prompt optimization job to stop.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
