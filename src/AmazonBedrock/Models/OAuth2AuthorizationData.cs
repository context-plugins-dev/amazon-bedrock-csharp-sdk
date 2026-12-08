using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OAuth2AuthorizationData
{
    /// <summary>
    /// The URL to initiate the authorization process. This URL is provided when the OAuth2 access token requires user authorization.
    /// </summary>
    [JsonPropertyName("authorizationUrl")]
    public required string AuthorizationUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user identifier associated with the OAuth2 authorization session that is defined by AgentCore Gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
