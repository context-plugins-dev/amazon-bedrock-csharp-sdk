using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ModelCopyJobs;

/// <summary>
/// The inputs of the CreateModelCopyJob operation.
/// </summary>
public sealed record CreateModelCopyJobRequest
{
    public ModelCopyJobsRequest? Body { get; init; }
}
