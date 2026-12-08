using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Vpcconfigurations;

/// <summary>
/// The inputs of the ListVpcConfigurations operation.
/// </summary>
public sealed record ListVpcConfigurationsRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base whose VPC configurations you want to list.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The status to filter the results by. Only VPC configurations with the specified status are returned.
    /// </summary>
    public StatusListVpcConfigurations? Status { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If more results are available, the response returns a nextToken.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A pagination token to retrieve the next page of results, returned in a previous response when more results are available.
    /// </summary>
    public string? NextToken { get; init; }
}
