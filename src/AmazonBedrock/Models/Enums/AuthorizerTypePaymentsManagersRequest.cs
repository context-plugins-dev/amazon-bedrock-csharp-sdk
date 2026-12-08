using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authorizer to use for the payment manager. CUSTOM_JWT - Authorize with a bearer token. AWS_IAM - Authorize with your Amazon Web Services IAM credentials.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerTypePaymentsManagersRequest>))]
public sealed class AuthorizerTypePaymentsManagersRequest : OpenStringEnum<AuthorizerTypePaymentsManagersRequest>
{
    private AuthorizerTypePaymentsManagersRequest(string value) : base(value)
    {
    }

    public static readonly AuthorizerTypePaymentsManagersRequest CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerTypePaymentsManagersRequest AwsIam = new("AWS_IAM");

    public TResult Match<TResult>(Func<TResult> onCustomJwt, Func<TResult> onAwsIam, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomJwt => onCustomJwt(),
            _ when this == AwsIam => onAwsIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomJwt, Action onAwsIam, Action<string> otherwise)
    {
        if (this == CustomJwt) onCustomJwt();
        else if (this == AwsIam) onAwsIam();
        else otherwise(Value);
    }
}
