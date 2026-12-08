using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the UpdatePaymentCredentialProvider operation.
/// </summary>
public sealed record UpdatePaymentCredentialProviderRequest
{
    public IdentitiesUpdatePaymentCredentialProviderRequest? Body { get; init; }
}
