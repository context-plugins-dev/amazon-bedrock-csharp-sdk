using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetResourcePaymentToken operation.
/// </summary>
public sealed record GetResourcePaymentTokenRequest
{
    public IdentitiesPaymentTokenRequest? Body { get; init; }
}
