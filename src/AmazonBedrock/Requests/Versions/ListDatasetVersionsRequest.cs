namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the ListDatasetVersions operation.
/// </summary>
public sealed record ListDatasetVersionsRequest
{
    /// <summary>
    /// The unique identifier of the dataset.
    /// </summary>
    public required string DatasetId { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of versions to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
