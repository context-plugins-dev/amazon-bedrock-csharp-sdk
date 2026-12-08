using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetConsentPortal operation.
/// </summary>
public sealed record GetConsentPortalRequest
{
    public IdentitiesGetConsentPortalRequest? Body { get; init; }
}
