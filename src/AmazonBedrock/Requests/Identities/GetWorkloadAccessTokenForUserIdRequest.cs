using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetWorkloadAccessTokenForUserId operation.
/// </summary>
public sealed record GetWorkloadAccessTokenForUserIdRequest
{
    public IdentitiesGetWorkloadAccessTokenForUserIdRequest? Body { get; init; }
}
