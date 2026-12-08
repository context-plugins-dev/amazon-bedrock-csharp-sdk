using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Records;

/// <summary>
/// The inputs of the ListRegistryRecords operation.
/// </summary>
public sealed record ListRegistryRecordsRequest
{
    /// <summary>
    /// The identifier of the registry to list records from. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Filter registry records by name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Filter registry records by their current status. Possible values include CREATING, DRAFT, APPROVED, PENDING_APPROVAL, REJECTED, DEPRECATED, UPDATING, CREATE_FAILED, and UPDATE_FAILED.
    /// </summary>
    public StatusListRegistryRecords? Status { get; init; }

    /// <summary>
    /// Filter registry records by their descriptor type. Possible values are MCP, A2A, CUSTOM, and AGENT_SKILLS.
    /// </summary>
    public DescriptorTypeListRegistryRecords? DescriptorType { get; init; }
}
