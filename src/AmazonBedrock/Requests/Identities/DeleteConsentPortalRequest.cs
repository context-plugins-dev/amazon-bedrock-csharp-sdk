using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the DeleteConsentPortal operation.
/// </summary>
public sealed record DeleteConsentPortalRequest
{
    public IdentitiesDeleteConsentPortalRequest? Body { get; init; }
}
