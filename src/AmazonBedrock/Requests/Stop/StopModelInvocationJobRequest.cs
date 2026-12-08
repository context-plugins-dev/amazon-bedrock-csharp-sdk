namespace AmazonBedrock.Requests.Stop;

/// <summary>
/// The inputs of the StopModelInvocationJob operation.
/// </summary>
public sealed record StopModelInvocationJobRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the batch inference job to stop.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
