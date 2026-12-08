namespace AmazonBedrock.Requests.Evaluations;

/// <summary>
/// The inputs of the GetBatchEvaluation operation.
/// </summary>
public sealed record GetBatchEvaluationRequest
{
    /// <summary>
    /// The unique identifier of the batch evaluation to retrieve.
    /// </summary>
    public required string BatchEvaluationId { get; init; }
}
