using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetResourceOauth2Token operation.
/// </summary>
public sealed record GetResourceOauth2TokenRequest
{
    public IdentitiesOauth2TokenRequest? Body { get; init; }
}
