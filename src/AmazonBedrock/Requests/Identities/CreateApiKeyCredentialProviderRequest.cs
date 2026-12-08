using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the CreateApiKeyCredentialProvider operation.
/// </summary>
public sealed record CreateApiKeyCredentialProviderRequest
{
    public IdentitiesCreateApiKeyCredentialProviderRequest? Body { get; init; }
}
