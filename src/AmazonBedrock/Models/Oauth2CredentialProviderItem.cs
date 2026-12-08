using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record Oauth2CredentialProviderItem
{
    /// <summary>
    /// The name of the OAuth2 credential provider.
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
    /// The Amazon Resource Name (ARN) of the OAuth2 credential provider.
    /// </summary>
    [JsonPropertyName("credentialProviderArn")]
    public required string CredentialProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the OAuth2 credential provider was created.
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required string CreatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the OAuth2 credential provider was last updated.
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
