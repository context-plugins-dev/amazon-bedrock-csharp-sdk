using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetWorkloadAccessTokenForJwt operation.
/// </summary>
public sealed record GetWorkloadAccessTokenForJwtRequest
{
    public IdentitiesGetWorkloadAccessTokenForJwtRequest? Body { get; init; }
}
