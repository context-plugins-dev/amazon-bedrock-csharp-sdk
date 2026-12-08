using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Evaluations;

/// <summary>
/// The inputs of the StartBatchEvaluation operation.
/// </summary>
public sealed record StartBatchEvaluationRequest
{
    public EvaluationsBatchEvaluateRequest? Body { get; init; }
}
