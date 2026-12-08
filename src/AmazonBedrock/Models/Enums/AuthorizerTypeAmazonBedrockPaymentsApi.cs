using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authorizer for the created payment manager.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerTypeAmazonBedrockPaymentsApi>))]
public sealed class AuthorizerTypeAmazonBedrockPaymentsApi : OpenStringEnum<AuthorizerTypeAmazonBedrockPaymentsApi>
{
    private AuthorizerTypeAmazonBedrockPaymentsApi(string value) : base(value)
    {
    }

    public static readonly AuthorizerTypeAmazonBedrockPaymentsApi CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerTypeAmazonBedrockPaymentsApi AwsIam = new("AWS_IAM");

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
