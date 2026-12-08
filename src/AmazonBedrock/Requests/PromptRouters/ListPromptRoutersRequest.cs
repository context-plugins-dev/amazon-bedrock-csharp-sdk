using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.PromptRouters;

/// <summary>
/// The inputs of the ListPromptRouters operation.
/// </summary>
public sealed record ListPromptRoutersRequest
{
    /// <summary>
    /// The maximum number of prompt routers to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The type of the prompt routers, such as whether it's default or custom.
    /// </summary>
    public TypeListPromptRouters? Type { get; init; }
}
