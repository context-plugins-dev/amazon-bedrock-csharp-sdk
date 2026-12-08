using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.EvaluationJobs;

/// <summary>
/// The inputs of the CreateEvaluationJob operation.
/// </summary>
public sealed record CreateEvaluationJobRequest
{
    public EvaluationJobsRequest? Body { get; init; }
}
