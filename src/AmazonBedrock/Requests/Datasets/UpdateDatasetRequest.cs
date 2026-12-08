using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Datasets;

/// <summary>
/// The inputs of the UpdateDataset operation.
/// </summary>
public sealed record UpdateDatasetRequest
{
    /// <summary>
    /// The unique identifier of the dataset to update.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsRequestUpdateDataset? Body { get; init; }
}
