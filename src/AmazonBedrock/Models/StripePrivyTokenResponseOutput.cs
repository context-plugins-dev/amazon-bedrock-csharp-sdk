using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record StripePrivyTokenResponseOutput
{
    /// <summary>
    /// Base64-encoded ECDSA P-256 authorization signature (only present when includeAuthorizationSignature is true).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationSignature")]
    public string? AuthorizationSignature { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds when the authorization signature expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestExpiry")]
    public int? RequestExpiry { get; init; }

    /// <summary>
    /// The Privy app ID for the privy-app-id header.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Base64-encoded Basic Auth token (appId:appSecret) for the Authorization header.
    /// </summary>
    [JsonPropertyName("basicAuthToken")]
    public required string BasicAuthToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
