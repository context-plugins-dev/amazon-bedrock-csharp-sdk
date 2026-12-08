namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetModelInvocationJob operation.
/// </summary>
public sealed record GetModelInvocationJobRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the batch inference job.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
