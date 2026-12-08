using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authorizer to use for the registry. This controls the authorization method for the Search and Invoke APIs used by consumers, and does not affect the standard CRUDL APIs for registry and registry record management used by administrators. CUSTOM_JWT - Authorize with a bearer token. AWS_IAM - Authorize with your Amazon Web Services IAM credentials.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerTypeRegistriesRequest>))]
public sealed class AuthorizerTypeRegistriesRequest : OpenStringEnum<AuthorizerTypeRegistriesRequest>
{
    private AuthorizerTypeRegistriesRequest(string value) : base(value)
    {
    }

    public static readonly AuthorizerTypeRegistriesRequest CustomJwt = new("CUSTOM_JWT");

    public static readonly AuthorizerTypeRegistriesRequest AwsIam = new("AWS_IAM");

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
