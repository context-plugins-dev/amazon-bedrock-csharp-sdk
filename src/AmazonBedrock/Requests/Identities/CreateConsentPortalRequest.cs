using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the CreateConsentPortal operation.
/// </summary>
public sealed record CreateConsentPortalRequest
{
    public IdentitiesCreateConsentPortalRequest? Body { get; init; }
}
