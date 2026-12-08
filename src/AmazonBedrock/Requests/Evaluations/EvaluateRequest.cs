using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Evaluations;

/// <summary>
/// The inputs of the Evaluate operation.
/// </summary>
public sealed record EvaluateRequest
{
    /// <summary>
    /// The unique identifier of the evaluator to use for scoring. Can be a built-in evaluator (e.g., Builtin.Helpfulness, Builtin.Correctness) or a custom evaluator Id created through the control plane API.
    /// </summary>
    public required string EvaluatorId { get; init; }

    public EvaluationsEvaluateRequest? Body { get; init; }
}
