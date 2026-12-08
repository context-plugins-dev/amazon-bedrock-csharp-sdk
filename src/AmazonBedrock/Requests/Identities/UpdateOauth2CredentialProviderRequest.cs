using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the UpdateOauth2CredentialProvider operation.
/// </summary>
public sealed record UpdateOauth2CredentialProviderRequest
{
    public IdentitiesUpdateOauth2CredentialProviderRequest? Body { get; init; }
}
