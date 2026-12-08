using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetApiKeyCredentialProvider operation.
/// </summary>
public sealed record GetApiKeyCredentialProviderRequest
{
    public IdentitiesGetApiKeyCredentialProviderRequest? Body { get; init; }
}
