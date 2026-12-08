using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Identities;

/// <summary>
/// The inputs of the ListPaymentCredentialProviders operation.
/// </summary>
public sealed record ListPaymentCredentialProvidersRequest
{
    public IdentitiesListPaymentCredentialProvidersRequest? Body { get; init; }
}
