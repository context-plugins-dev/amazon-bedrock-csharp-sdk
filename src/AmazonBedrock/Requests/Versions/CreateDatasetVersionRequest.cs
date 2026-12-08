using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the CreateDatasetVersion operation.
/// </summary>
public sealed record CreateDatasetVersionRequest
{
    /// <summary>
    /// The unique identifier of the dataset to publish a version for.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsVersionsRequest? Body { get; init; }
}
