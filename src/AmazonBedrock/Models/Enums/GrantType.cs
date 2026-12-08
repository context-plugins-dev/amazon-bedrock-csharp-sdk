using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The OAuth 2.0 grant type to use for authentication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GrantType>))]
public sealed class GrantType : OpenStringEnum<GrantType>
{
    private GrantType(string value) : base(value)
    {
    }

    public static readonly GrantType ClientCredentials = new("CLIENT_CREDENTIALS");

    public static readonly GrantType AuthorizationCode = new("AUTHORIZATION_CODE");

    public static readonly GrantType TokenExchange = new("TOKEN_EXCHANGE");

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
