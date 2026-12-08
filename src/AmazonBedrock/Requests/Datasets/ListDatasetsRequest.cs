namespace AmazonBedrock.Requests.Datasets;

/// <summary>
/// The inputs of the ListDatasets operation.
/// </summary>
public sealed record ListDatasetsRequest
{
    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of datasets to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
