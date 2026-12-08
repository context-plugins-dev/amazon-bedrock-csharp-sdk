using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the CreatePaymentCredentialProvider operation.
/// </summary>
public sealed record CreatePaymentCredentialProviderRequest
{
    public IdentitiesCreatePaymentCredentialProviderRequest? Body { get; init; }
}
