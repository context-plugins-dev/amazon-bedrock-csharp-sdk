using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the UpdateConsentPortal operation.
/// </summary>
public sealed record UpdateConsentPortalRequest
{
    public IdentitiesUpdateConsentPortalRequest? Body { get; init; }
}
