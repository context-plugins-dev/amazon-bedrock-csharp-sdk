using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The grant type for the on-behalf-of token exchange.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GrantTypeAmazonBedrockIdentitiesApi>))]
public sealed class GrantTypeAmazonBedrockIdentitiesApi : OpenStringEnum<GrantTypeAmazonBedrockIdentitiesApi>
{
    private GrantTypeAmazonBedrockIdentitiesApi(string value) : base(value)
    {
    }

    public static readonly GrantTypeAmazonBedrockIdentitiesApi TokenExchange = new("TOKEN_EXCHANGE");

    public static readonly GrantTypeAmazonBedrockIdentitiesApi JwtAuthorizationGrant = new("JWT_AUTHORIZATION_GRANT");

    public TResult Match<TResult>(Func<TResult> onTokenExchange,
        Func<TResult> onJwtAuthorizationGrant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TokenExchange => onTokenExchange(),
            _ when this == JwtAuthorizationGrant => onJwtAuthorizationGrant(),
            _ => otherwise(Value)
        };

    public void Match(Action onTokenExchange, Action onJwtAuthorizationGrant, Action<string> otherwise)
    {
        if (this == TokenExchange) onTokenExchange();
        else if (this == JwtAuthorizationGrant) onJwtAuthorizationGrant();
        else otherwise(Value);
    }
}
