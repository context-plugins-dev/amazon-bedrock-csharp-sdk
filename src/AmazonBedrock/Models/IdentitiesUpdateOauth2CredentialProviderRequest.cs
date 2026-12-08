using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record IdentitiesUpdateOauth2CredentialProviderRequest
{
    /// <summary>
    /// The name of the OAuth2 credential provider to update.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The vendor of the OAuth2 credential provider.
    /// </summary>
    [JsonPropertyName("credentialProviderVendor")]
    public required CredentialProviderVendorGoogleOauth2 CredentialProviderVendor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("oauth2ProviderConfigInput")]
    public required Oauth2ProviderConfigInput Oauth2ProviderConfigInput
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
