using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesPaymentTokenRequest
{
    /// <summary>
    /// Workload access token for authorization.
    /// </summary>
    [JsonPropertyName("workloadIdentityToken")]
    public required string WorkloadIdentityToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the payment credential provider to use.
    /// </summary>
    [JsonPropertyName("resourceCredentialProviderName")]
    public required string ResourceCredentialProviderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("paymentTokenRequest")]
    public required PaymentTokenRequestInput PaymentTokenRequest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
