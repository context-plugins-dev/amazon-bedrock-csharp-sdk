using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetResourceApiKey operation.
/// </summary>
public sealed record GetResourceApiKeyRequest
{
    public IdentitiesApiKeyRequest? Body { get; init; }
}
