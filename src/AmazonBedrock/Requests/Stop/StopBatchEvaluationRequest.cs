namespace AmazonBedrock.Requests.Stop;

/// <summary>
/// The inputs of the StopBatchEvaluation operation.
/// </summary>
public sealed record StopBatchEvaluationRequest
{
    /// <summary>
    /// The unique identifier of the batch evaluation to stop.
    /// </summary>
    public required string BatchEvaluationId { get; init; }
}
