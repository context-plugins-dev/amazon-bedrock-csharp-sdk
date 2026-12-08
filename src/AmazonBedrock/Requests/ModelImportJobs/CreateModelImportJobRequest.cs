using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ModelImportJobs;

/// <summary>
/// The inputs of the CreateModelImportJob operation.
/// </summary>
public sealed record CreateModelImportJobRequest
{
    public ModelImportJobsRequest? Body { get; init; }
}
