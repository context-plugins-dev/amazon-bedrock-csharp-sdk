using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the DeleteApiKeyCredentialProvider operation.
/// </summary>
public sealed record DeleteApiKeyCredentialProviderRequest
{
    public IdentitiesDeleteApiKeyCredentialProviderRequest? Body { get; init; }
}
