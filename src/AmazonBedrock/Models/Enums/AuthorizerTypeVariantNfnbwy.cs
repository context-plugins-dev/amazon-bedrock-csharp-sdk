using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated authorizer type for the gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerTypeVariantNfnbwy>))]
public sealed class AuthorizerTypeVariantNfnbwy : OpenStringEnum<AuthorizerTypeVariantNfnbwy>
{
    private AuthorizerTypeVariantNfnbwy(string value) : base(value)
    {
    }

    public static readonly AuthorizerTypeVariantNfnbwy CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerTypeVariantNfnbwy AwsIam = new("AWS_IAM");

    public static readonly AuthorizerTypeVariantNfnbwy None = new("NONE");

    public static readonly AuthorizerTypeVariantNfnbwy AuthenticateOnly = new("AUTHENTICATE_ONLY");

    public TResult Match<TResult>(Func<TResult> onCustomJwt,
        Func<TResult> onAwsIam,
        Func<TResult> onNone,
        Func<TResult> onAuthenticateOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomJwt => onCustomJwt(),
            _ when this == AwsIam => onAwsIam(),
            _ when this == None => onNone(),
            _ when this == AuthenticateOnly => onAuthenticateOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomJwt,
        Action onAwsIam,
        Action onNone,
        Action onAuthenticateOnly,
        Action<string> otherwise)
    {
        if (this == CustomJwt) onCustomJwt();
        else if (this == AwsIam) onAwsIam();
        else if (this == None) onNone();
        else if (this == AuthenticateOnly) onAuthenticateOnly();
        else otherwise(Value);
    }
}
