using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of credential provider. OAUTH - OAuth-based authentication. IAM - Amazon Web Services IAM-based authentication using SigV4 signing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderTypeAmazonBedrockRecordsApi>))]
public sealed class CredentialProviderTypeAmazonBedrockRecordsApi : OpenStringEnum<CredentialProviderTypeAmazonBedrockRecordsApi>
{
    private CredentialProviderTypeAmazonBedrockRecordsApi(string value) : base(value)
    {
    }

    public static readonly CredentialProviderTypeAmazonBedrockRecordsApi Oauth = new("OAUTH");

    public static readonly CredentialProviderTypeAmazonBedrockRecordsApi Iam = new("IAM");

    public TResult Match<TResult>(Func<TResult> onOauth, Func<TResult> onIam, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Oauth => onOauth(),
            _ when this == Iam => onIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onOauth, Action onIam, Action<string> otherwise)
    {
        if (this == Oauth) onOauth();
        else if (this == Iam) onIam();
        else otherwise(Value);
    }
}
