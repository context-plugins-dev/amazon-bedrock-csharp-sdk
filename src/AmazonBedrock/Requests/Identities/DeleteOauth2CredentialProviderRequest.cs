using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the DeleteOauth2CredentialProvider operation.
/// </summary>
public sealed record DeleteOauth2CredentialProviderRequest
{
    public IdentitiesDeleteOauth2CredentialProviderRequest? Body { get; init; }
}
