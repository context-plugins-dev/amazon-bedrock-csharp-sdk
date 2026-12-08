using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authorizer used by the gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerType>))]
public sealed class AuthorizerType : OpenStringEnum<AuthorizerType>
{
    private AuthorizerType(string value) : base(value)
    {
    }

    public static readonly AuthorizerType CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerType AwsIam = new("AWS_IAM");

    public static readonly AuthorizerType None = new("NONE");

    public static readonly AuthorizerType AuthenticateOnly = new("AUTHENTICATE_ONLY");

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
