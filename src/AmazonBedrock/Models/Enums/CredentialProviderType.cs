using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of credential provider. This field specifies which authentication method the gateway uses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderType>))]
public sealed class CredentialProviderType : OpenStringEnum<CredentialProviderType>
{
    private CredentialProviderType(string value) : base(value)
    {
    }

    public static readonly CredentialProviderType GatewayIamRole = new("GATEWAY_IAM_ROLE");

    public static readonly CredentialProviderType Oauth = new("OAUTH");

    public static readonly CredentialProviderType ApiKey = new("API_KEY");

    public static readonly CredentialProviderType CallerIamCredentials = new("CALLER_IAM_CREDENTIALS");

    public static readonly CredentialProviderType JwtPassthrough = new("JWT_PASSTHROUGH");

    public TResult Match<TResult>(Func<TResult> onGatewayIamRole,
        Func<TResult> onOauth,
        Func<TResult> onApiKey,
        Func<TResult> onCallerIamCredentials,
        Func<TResult> onJwtPassthrough,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GatewayIamRole => onGatewayIamRole(),
            _ when this == Oauth => onOauth(),
            _ when this == ApiKey => onApiKey(),
            _ when this == CallerIamCredentials => onCallerIamCredentials(),
            _ when this == JwtPassthrough => onJwtPassthrough(),
            _ => otherwise(Value)
        };

    public void Match(Action onGatewayIamRole,
        Action onOauth,
        Action onApiKey,
        Action onCallerIamCredentials,
        Action onJwtPassthrough,
        Action<string> otherwise)
    {
        if (this == GatewayIamRole) onGatewayIamRole();
        else if (this == Oauth) onOauth();
        else if (this == ApiKey) onApiKey();
        else if (this == CallerIamCredentials) onCallerIamCredentials();
        else if (this == JwtPassthrough) onJwtPassthrough();
        else otherwise(Value);
    }
}
