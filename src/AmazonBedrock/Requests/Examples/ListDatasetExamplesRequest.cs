namespace AmazonBedrock.Requests.Examples;

/// <summary>
/// The inputs of the ListDatasetExamples operation.
/// </summary>
public sealed record ListDatasetExamplesRequest
{
    /// <summary>
    /// The unique identifier of the dataset.
    /// </summary>
    public required string DatasetId { get; init; }

    /// <summary>
    /// Version to paginate: "DRAFT" or a version number. Defaults to DRAFT if absent. Only used on the first request; for subsequent pages, the version is extracted from the pagination token.
    /// </summary>
    public string? DatasetVersion { get; init; }

    /// <summary>
    /// Maximum number of examples to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
