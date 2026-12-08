using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the ListConsentPortals operation.
/// </summary>
public sealed record ListConsentPortalsRequest
{
    public IdentitiesListConsentPortalsRequest? Body { get; init; }
}
