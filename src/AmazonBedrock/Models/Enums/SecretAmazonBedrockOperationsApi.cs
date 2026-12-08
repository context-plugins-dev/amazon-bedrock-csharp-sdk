using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SecretAmazonBedrockOperationsApi>))]
public sealed class SecretAmazonBedrockOperationsApi : OpenStringEnum<SecretAmazonBedrockOperationsApi>
{
    private SecretAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly SecretAmazonBedrockOperationsApi ApiKey = new("API_KEY");

    public static readonly SecretAmazonBedrockOperationsApi WalletSecret = new("WALLET_SECRET");

    public TResult Match<TResult>(Func<TResult> onApiKey,
        Func<TResult> onWalletSecret,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApiKey => onApiKey(),
            _ when this == WalletSecret => onWalletSecret(),
            _ => otherwise(Value)
        };

    public void Match(Action onApiKey, Action onWalletSecret, Action<string> otherwise)
    {
        if (this == ApiKey) onApiKey();
        else if (this == WalletSecret) onWalletSecret();
        else otherwise(Value);
    }
}
