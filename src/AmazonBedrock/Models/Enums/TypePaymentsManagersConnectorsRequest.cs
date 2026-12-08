using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of payment connector, which determines the payment provider integration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePaymentsManagersConnectorsRequest>))]
public sealed class TypePaymentsManagersConnectorsRequest : OpenStringEnum<TypePaymentsManagersConnectorsRequest>
{
    private TypePaymentsManagersConnectorsRequest(string value) : base(value)
    {
    }

    public static readonly TypePaymentsManagersConnectorsRequest CoinbaseCdp = new("CoinbaseCDP");

    public static readonly TypePaymentsManagersConnectorsRequest StripePrivy = new("StripePrivy");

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
