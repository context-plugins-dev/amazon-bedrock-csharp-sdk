using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the DeletePaymentCredentialProvider operation.
/// </summary>
public sealed record DeletePaymentCredentialProviderRequest
{
    public IdentitiesDeletePaymentCredentialProviderRequest? Body { get; init; }
}
