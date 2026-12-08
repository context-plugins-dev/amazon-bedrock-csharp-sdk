using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authorizer for the updated payment manager.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerTypeUpdatePaymentManagerResponse>))]
public sealed class AuthorizerTypeUpdatePaymentManagerResponse : OpenStringEnum<AuthorizerTypeUpdatePaymentManagerResponse>
{
    private AuthorizerTypeUpdatePaymentManagerResponse(string value) : base(value)
    {
    }

    public static readonly AuthorizerTypeUpdatePaymentManagerResponse CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerTypeUpdatePaymentManagerResponse AwsIam = new("AWS_IAM");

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
