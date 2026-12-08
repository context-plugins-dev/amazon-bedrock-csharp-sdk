using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The supported authentication type to authenticate and connect to your Confluence instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthType>))]
public sealed class AuthType : OpenStringEnum<AuthType>
{
    private AuthType(string value) : base(value)
    {
    }

    public static readonly AuthType Basic = new("BASIC");

    public static readonly AuthType Oauth2ClientCredentials = new("OAUTH2_CLIENT_CREDENTIALS");

    public TResult Match<TResult>(Func<TResult> onBasic,
        Func<TResult> onOauth2ClientCredentials,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Oauth2ClientCredentials => onOauth2ClientCredentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onOauth2ClientCredentials, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Oauth2ClientCredentials) onOauth2ClientCredentials();
        else otherwise(Value);
    }
}
