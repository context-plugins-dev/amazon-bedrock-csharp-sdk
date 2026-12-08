using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Evaluators;

/// <summary>
/// The inputs of the UpdateEvaluator operation.
/// </summary>
public sealed record UpdateEvaluatorRequest
{
    /// <summary>
    /// The unique identifier of the evaluator to update.
    /// </summary>
    public required string EvaluatorId { get; init; }

    public EvaluatorsRequest? Body { get; init; }
}
