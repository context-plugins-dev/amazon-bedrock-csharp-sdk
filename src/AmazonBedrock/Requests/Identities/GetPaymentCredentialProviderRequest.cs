using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the GetPaymentCredentialProvider operation.
/// </summary>
public sealed record GetPaymentCredentialProviderRequest
{
    public IdentitiesGetPaymentCredentialProviderRequest? Body { get; init; }
}
