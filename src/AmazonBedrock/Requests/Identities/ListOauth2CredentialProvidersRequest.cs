using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the ListOauth2CredentialProviders operation.
/// </summary>
public sealed record ListOauth2CredentialProvidersRequest
{
    public IdentitiesListOauth2CredentialProvidersRequest? Body { get; init; }
}
