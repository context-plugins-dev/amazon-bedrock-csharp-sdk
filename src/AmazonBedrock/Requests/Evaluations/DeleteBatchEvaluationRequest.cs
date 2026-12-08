namespace AmazonBedrock.Requests.Evaluations;

/// <summary>
/// The inputs of the DeleteBatchEvaluation operation.
/// </summary>
public sealed record DeleteBatchEvaluationRequest
{
    /// <summary>
    /// The unique identifier of the batch evaluation to delete.
    /// </summary>
    public required string BatchEvaluationId { get; init; }
}
