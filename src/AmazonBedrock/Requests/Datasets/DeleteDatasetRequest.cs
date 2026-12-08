namespace AmazonBedrock.Requests.Datasets;

/// <summary>
/// The inputs of the DeleteDataset operation.
/// </summary>
public sealed record DeleteDatasetRequest
{
    /// <summary>
    /// The unique identifier of the dataset to delete.
    /// </summary>
    public required string DatasetId { get; init; }

    /// <summary>
    /// Optional version to delete. If absent, deletes the entire dataset. If provided, deletes only that specific version.
    /// </summary>
    public string? DatasetVersion { get; init; }
}
