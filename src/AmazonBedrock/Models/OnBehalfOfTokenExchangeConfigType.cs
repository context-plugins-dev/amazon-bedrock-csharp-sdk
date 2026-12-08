using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record OnBehalfOfTokenExchangeConfigType
{
    /// <summary>
    /// The grant type for the on-behalf-of token exchange.
    /// </summary>
    [JsonPropertyName("grantType")]
    public required GrantTypeAmazonBedrockIdentitiesApi GrantType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenExchangeGrantTypeConfig")]
    public TokenExchangeGrantTypeConfigType? TokenExchangeGrantTypeConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onBehalfOfAuthenticationConfig")]
    public OnBehalfOfAuthenticationConfig? OnBehalfOfAuthenticationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
