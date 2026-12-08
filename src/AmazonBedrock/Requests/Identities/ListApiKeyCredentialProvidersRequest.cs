using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the ListApiKeyCredentialProviders operation.
/// </summary>
public sealed record ListApiKeyCredentialProvidersRequest
{
    public IdentitiesListApiKeyCredentialProvidersRequest? Body { get; init; }
}
