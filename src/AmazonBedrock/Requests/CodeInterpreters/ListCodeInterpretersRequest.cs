using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.CodeInterpreters;

/// <summary>
/// The inputs of the ListCodeInterpreters operation.
/// </summary>
public sealed record ListCodeInterpretersRequest
{
    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The type of code interpreters to list.
    /// </summary>
    public TypeListBrowsers? Type { get; init; }
}
