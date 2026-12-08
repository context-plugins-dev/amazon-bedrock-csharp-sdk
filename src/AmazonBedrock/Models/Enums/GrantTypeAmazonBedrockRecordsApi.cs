using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The OAuth grant type. Currently only CLIENT_CREDENTIALS is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GrantTypeAmazonBedrockRecordsApi>))]
public sealed class GrantTypeAmazonBedrockRecordsApi : OpenStringEnum<GrantTypeAmazonBedrockRecordsApi>
{
    private GrantTypeAmazonBedrockRecordsApi(string value) : base(value)
    {
    }

    public static readonly GrantTypeAmazonBedrockRecordsApi ClientCredentials = new("CLIENT_CREDENTIALS");

    public TResult Match<TResult>(Func<TResult> onClientCredentials, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClientCredentials => onClientCredentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onClientCredentials, Action<string> otherwise)
    {
        if (this == ClientCredentials) onClientCredentials();
        else otherwise(Value);
    }
}
