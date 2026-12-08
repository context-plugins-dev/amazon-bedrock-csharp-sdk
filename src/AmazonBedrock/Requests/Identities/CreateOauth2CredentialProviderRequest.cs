using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the CreateOauth2CredentialProvider operation.
/// </summary>
public sealed record CreateOauth2CredentialProviderRequest
{
    public IdentitiesCreateOauth2CredentialProviderRequest? Body { get; init; }
}
