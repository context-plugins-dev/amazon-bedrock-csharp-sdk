using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdatePaymentCredentialProviderResponse
{
    /// <summary>
    /// The name of the updated payment credential provider.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The vendor type for the updated payment credential provider.
    /// </summary>
    [JsonPropertyName("credentialProviderVendor")]
    public required CredentialProviderVendorUpdatePaymentCredentialProviderResponse CredentialProviderVendor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the updated payment credential provider.
    /// </summary>
    [JsonPropertyName("credentialProviderArn")]
    public required string CredentialProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("providerConfigurationOutput")]
    public required PaymentProviderConfigurationOutput ProviderConfigurationOutput
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the payment credential provider was created.
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required string CreatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the payment credential provider was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedTime")]
    public required string LastUpdatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
