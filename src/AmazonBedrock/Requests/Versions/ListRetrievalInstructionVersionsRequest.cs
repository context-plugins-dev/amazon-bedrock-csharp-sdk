namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the ListRetrievalInstructionVersions operation.
/// </summary>
public sealed record ListRetrievalInstructionVersionsRequest
{
    /// <summary>
    /// The identifier of the retrieval instruction whose versions to list.
    /// </summary>
    public required string RetrievalInstructionId { get; init; }

    /// <summary>
    /// Specifies the maximum number of versions to return in a single page. The service enforces the effective upper bound.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from a previous ListRetrievalInstructionVersions response.
    /// </summary>
    public string? NextToken { get; init; }
}
