using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated authorizer type for the payment manager.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerTypePaymentsManagersRequestUpdatePaymentManager>))]
public sealed class AuthorizerTypePaymentsManagersRequestUpdatePaymentManager : OpenStringEnum<AuthorizerTypePaymentsManagersRequestUpdatePaymentManager>
{
    private AuthorizerTypePaymentsManagersRequestUpdatePaymentManager(string value) : base(value)
    {
    }

    public static readonly AuthorizerTypePaymentsManagersRequestUpdatePaymentManager CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerTypePaymentsManagersRequestUpdatePaymentManager AwsIam = new("AWS_IAM");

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
