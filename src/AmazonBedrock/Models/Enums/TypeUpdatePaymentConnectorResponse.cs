using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the updated payment connector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeUpdatePaymentConnectorResponse>))]
public sealed class TypeUpdatePaymentConnectorResponse : OpenStringEnum<TypeUpdatePaymentConnectorResponse>
{
    private TypeUpdatePaymentConnectorResponse(string value) : base(value)
    {
    }

    public static readonly TypeUpdatePaymentConnectorResponse CoinbaseCdp = new("CoinbaseCDP");

    public static readonly TypeUpdatePaymentConnectorResponse StripePrivy = new("StripePrivy");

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
