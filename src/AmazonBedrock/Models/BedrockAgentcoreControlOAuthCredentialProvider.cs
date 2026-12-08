using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentcoreControlOAuthCredentialProvider
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the OAuth credential provider. This ARN identifies the provider in Amazon Web Services.
    /// </summary>
    [JsonPropertyName("providerArn")]
    public required string ProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth scopes for the credential provider. These scopes define the level of access requested from the OAuth provider.
    /// </summary>
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<string> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The custom parameters for the OAuth credential provider. These parameters provide additional configuration for the OAuth authentication process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customParameters")]
    public IReadOnlyDictionary<string, string>? CustomParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies the kind of credentials to use for authorization: CLIENT_CREDENTIALS - Authorization with a client ID and secret. AUTHORIZATION_CODE - Authorization with a token that is specific to an individual end user. TOKEN_EXCHANGE - Authorization using on-behalf-of token exchange. An inbound user token is exchanged for a downstream access token scoped to the target audience.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grantType")]
    public GrantTypeAmazonBedrockOperationsApi? GrantType { get; init; }

    /// <summary>
    /// The URL where the end user's browser is redirected after obtaining the authorization code. Generally points to the customer's application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultReturnUrl")]
    public string? DefaultReturnUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentcoreControlOAuthCredentialProvider? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProviderArn.ValueEquals(other.ProviderArn)
            && Scopes.ValueEquals(other.Scopes)
            && CustomParameters.ValueEquals(other.CustomParameters)
            && GrantType.ValueEquals(other.GrantType)
            && DefaultReturnUrl.ValueEquals(other.DefaultReturnUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProviderArn);
        hash.AddValue(Scopes);
        hash.AddValue(CustomParameters);
        hash.AddValue(GrantType);
        hash.AddValue(DefaultReturnUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
