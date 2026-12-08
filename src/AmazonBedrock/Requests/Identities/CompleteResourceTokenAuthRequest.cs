using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the CompleteResourceTokenAuth operation.
/// </summary>
public sealed record CompleteResourceTokenAuthRequest
{
    public IdentitiesCompleteResourceTokenAuthRequest? Body { get; init; }
}
