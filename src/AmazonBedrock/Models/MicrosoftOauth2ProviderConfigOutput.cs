using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MicrosoftOauth2ProviderConfigOutput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("oauthDiscovery")]
    public required Oauth2Discovery OauthDiscovery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client ID for the Microsoft OAuth2 provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
