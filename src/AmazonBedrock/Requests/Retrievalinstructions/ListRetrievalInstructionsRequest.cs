using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Retrievalinstructions;

/// <summary>
/// The inputs of the ListRetrievalInstructions operation.
/// </summary>
public sealed record ListRetrievalInstructionsRequest
{
    /// <summary>
    /// Return only instructions with this availability status.
    /// </summary>
    public StatusListRetrievalInstructions? Status { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single page. The effective upper bound is enforced service-side.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from a previous ListRetrievalInstructions response.
    /// </summary>
    public string? NextToken { get; init; }
}
