using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Registries;

/// <summary>
/// The inputs of the ListRegistries operation.
/// </summary>
public sealed record ListRegistriesRequest
{
    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Filter registries by their current status. Possible values include CREATING, READY, UPDATING, CREATE_FAILED, UPDATE_FAILED, DELETING, and DELETE_FAILED.
    /// </summary>
    public StatusListRegistries? Status { get; init; }

    /// <summary>
    /// Filter registries by their authorizer type. Possible values are CUSTOM_JWT and AWS_IAM. For more information about authorizer types, see the RegistryAuthorizerType enum.
    /// </summary>
    public AuthorizerTypeListRegistries? AuthorizerType { get; init; }
}
