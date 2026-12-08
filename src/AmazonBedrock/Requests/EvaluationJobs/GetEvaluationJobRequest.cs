namespace AmazonBedrock.Requests.EvaluationJobs;

/// <summary>
/// The inputs of the GetEvaluationJob operation.
/// </summary>
public sealed record GetEvaluationJobRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the evaluation job you want get information on.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
