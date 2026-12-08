using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.EvaluationJobs;

/// <summary>
/// The inputs of the BatchDeleteEvaluationJob operation.
/// </summary>
public sealed record BatchDeleteEvaluationJobRequest
{
    public EvaluationJobsBatchDeleteRequest? Body { get; init; }
}
