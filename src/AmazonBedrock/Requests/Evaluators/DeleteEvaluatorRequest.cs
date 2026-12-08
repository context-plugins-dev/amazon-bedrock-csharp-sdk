namespace AmazonBedrock.Requests.Evaluators;

/// <summary>
/// The inputs of the DeleteEvaluator operation.
/// </summary>
public sealed record DeleteEvaluatorRequest
{
    /// <summary>
    /// The unique identifier of the evaluator to delete.
    /// </summary>
    public required string EvaluatorId { get; init; }
}
