namespace AmazonBedrock.Requests.ModelImportJobs;

/// <summary>
/// The inputs of the GetModelImportJob operation.
/// </summary>
public sealed record GetModelImportJobRequest
{
    /// <summary>
    /// The identifier of the import job.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
