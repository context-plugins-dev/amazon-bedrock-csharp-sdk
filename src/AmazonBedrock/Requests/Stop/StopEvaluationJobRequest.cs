namespace AmazonBedrock.Requests.Stop;

/// <summary>
/// The inputs of the StopEvaluationJob operation.
/// </summary>
public sealed record StopEvaluationJobRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the evaluation job you want to stop.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
