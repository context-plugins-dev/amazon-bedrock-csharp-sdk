using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The supported authentication type to authenticate and connect to your SharePoint site/sites.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthTypeSharePointSourceConfiguration>))]
public sealed class AuthTypeSharePointSourceConfiguration : OpenStringEnum<AuthTypeSharePointSourceConfiguration>
{
    private AuthTypeSharePointSourceConfiguration(string value) : base(value)
    {
    }

    public static readonly AuthTypeSharePointSourceConfiguration Oauth2ClientCredentials = new(
        "OAUTH2_CLIENT_CREDENTIALS");

    public static readonly AuthTypeSharePointSourceConfiguration Oauth2SharepointAppOnlyClientCredentials = new(
        "OAUTH2_SHAREPOINT_APP_ONLY_CLIENT_CREDENTIALS");

    public TResult Match<TResult>(Func<TResult> onOauth2ClientCredentials,
        Func<TResult> onOauth2SharepointAppOnlyClientCredentials,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Oauth2ClientCredentials => onOauth2ClientCredentials(),
            _ when this == Oauth2SharepointAppOnlyClientCredentials => onOauth2SharepointAppOnlyClientCredentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onOauth2ClientCredentials,
        Action onOauth2SharepointAppOnlyClientCredentials,
        Action<string> otherwise)
    {
        if (this == Oauth2ClientCredentials) onOauth2ClientCredentials();
        else if (this == Oauth2SharepointAppOnlyClientCredentials) onOauth2SharepointAppOnlyClientCredentials();
        else otherwise(Value);
    }
}
