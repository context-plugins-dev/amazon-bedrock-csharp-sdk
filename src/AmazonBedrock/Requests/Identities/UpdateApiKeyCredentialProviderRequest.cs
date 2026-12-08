using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the UpdateApiKeyCredentialProvider operation.
/// </summary>
public sealed record UpdateApiKeyCredentialProviderRequest
{
    public IdentitiesUpdateApiKeyCredentialProviderRequest? Body { get; init; }
}
