namespace AmazonBedrock.Requests.Datasets;

/// <summary>
/// The inputs of the GetDataset operation.
/// </summary>
public sealed record GetDatasetRequest
{
    /// <summary>
    /// The unique identifier of the dataset to retrieve.
    /// </summary>
    public required string DatasetId { get; init; }

    /// <summary>
    /// Version to retrieve: "DRAFT" or a version number. Defaults to DRAFT if absent.
    /// </summary>
    public string? DatasetVersion { get; init; }
}
