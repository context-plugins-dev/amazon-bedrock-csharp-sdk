using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authorizer to use for the gateway. CUSTOM_JWT - Authorize with a bearer token. AWS_IAM - Authorize with your Amazon Web Services IAM credentials. NONE - No authorization
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerTypeGatewaysRequest>))]
public sealed class AuthorizerTypeGatewaysRequest : OpenStringEnum<AuthorizerTypeGatewaysRequest>
{
    private AuthorizerTypeGatewaysRequest(string value) : base(value)
    {
    }

    public static readonly AuthorizerTypeGatewaysRequest CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerTypeGatewaysRequest AwsIam = new("AWS_IAM");

    public static readonly AuthorizerTypeGatewaysRequest None = new("NONE");

    public static readonly AuthorizerTypeGatewaysRequest AuthenticateOnly = new("AUTHENTICATE_ONLY");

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
