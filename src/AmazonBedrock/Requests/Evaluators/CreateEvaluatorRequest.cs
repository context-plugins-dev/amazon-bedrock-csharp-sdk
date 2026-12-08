using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Evaluators;

/// <summary>
/// The inputs of the CreateEvaluator operation.
/// </summary>
public sealed record CreateEvaluatorRequest
{
    public EvaluatorsCreateRequest? Body { get; init; }
}
