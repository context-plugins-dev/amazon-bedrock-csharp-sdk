using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetWorkloadAccessToken operation.
/// </summary>
public sealed record GetWorkloadAccessTokenRequest
{
    public IdentitiesGetWorkloadAccessTokenRequest? Body { get; init; }
}
