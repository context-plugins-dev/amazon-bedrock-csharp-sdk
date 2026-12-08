using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetOauth2CredentialProvider operation.
/// </summary>
public sealed record GetOauth2CredentialProviderRequest
{
    public IdentitiesGetOauth2CredentialProviderRequest? Body { get; init; }
}
