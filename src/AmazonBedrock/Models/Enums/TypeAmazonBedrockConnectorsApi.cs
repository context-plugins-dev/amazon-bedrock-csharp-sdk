using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the created payment connector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockConnectorsApi>))]
public sealed class TypeAmazonBedrockConnectorsApi : OpenStringEnum<TypeAmazonBedrockConnectorsApi>
{
    private TypeAmazonBedrockConnectorsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockConnectorsApi CoinbaseCdp = new("CoinbaseCDP");

    public static readonly TypeAmazonBedrockConnectorsApi StripePrivy = new("StripePrivy");

    public TResult Match<TResult>(Func<TResult> onCoinbaseCdp,
        Func<TResult> onStripePrivy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CoinbaseCdp => onCoinbaseCdp(),
            _ when this == StripePrivy => onStripePrivy(),
            _ => otherwise(Value)
        };

    public void Match(Action onCoinbaseCdp, Action onStripePrivy, Action<string> otherwise)
    {
        if (this == CoinbaseCdp) onCoinbaseCdp();
        else if (this == StripePrivy) onStripePrivy();
        else otherwise(Value);
    }
}
