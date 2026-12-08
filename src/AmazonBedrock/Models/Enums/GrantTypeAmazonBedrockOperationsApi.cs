using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies the kind of credentials to use for authorization: CLIENT_CREDENTIALS - Authorization with a client ID and secret. AUTHORIZATION_CODE - Authorization with a token that is specific to an individual end user. TOKEN_EXCHANGE - Authorization using on-behalf-of token exchange. An inbound user token is exchanged for a downstream access token scoped to the target audience.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GrantTypeAmazonBedrockOperationsApi>))]
public sealed class GrantTypeAmazonBedrockOperationsApi : OpenStringEnum<GrantTypeAmazonBedrockOperationsApi>
{
    private GrantTypeAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly GrantTypeAmazonBedrockOperationsApi ClientCredentials = new("CLIENT_CREDENTIALS");

    public static readonly GrantTypeAmazonBedrockOperationsApi AuthorizationCode = new("AUTHORIZATION_CODE");

    public static readonly GrantTypeAmazonBedrockOperationsApi TokenExchange = new("TOKEN_EXCHANGE");

    public TResult Match<TResult>(Func<TResult> onClientCredentials,
        Func<TResult> onAuthorizationCode,
        Func<TResult> onTokenExchange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClientCredentials => onClientCredentials(),
            _ when this == AuthorizationCode => onAuthorizationCode(),
            _ when this == TokenExchange => onTokenExchange(),
            _ => otherwise(Value)
        };

    public void Match(Action onClientCredentials,
        Action onAuthorizationCode,
        Action onTokenExchange,
        Action<string> otherwise)
    {
        if (this == ClientCredentials) onClientCredentials();
        else if (this == AuthorizationCode) onAuthorizationCode();
        else if (this == TokenExchange) onTokenExchange();
        else otherwise(Value);
    }
}
