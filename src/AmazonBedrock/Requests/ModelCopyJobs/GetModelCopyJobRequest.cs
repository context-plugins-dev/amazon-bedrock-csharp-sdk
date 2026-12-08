namespace AmazonBedrock.Requests.ModelCopyJobs;

/// <summary>
/// The inputs of the GetModelCopyJob operation.
/// </summary>
public sealed record GetModelCopyJobRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the model copy job.
    /// </summary>
    public required string JobArn { get; init; }
}
