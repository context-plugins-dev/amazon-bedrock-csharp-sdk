using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated type of the payment connector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePaymentsManagersConnectorsRequestUpdatePaymentConnector>))]
public sealed class TypePaymentsManagersConnectorsRequestUpdatePaymentConnector : OpenStringEnum<TypePaymentsManagersConnectorsRequestUpdatePaymentConnector>
{
    private TypePaymentsManagersConnectorsRequestUpdatePaymentConnector(string value) : base(value)
    {
    }

    public static readonly TypePaymentsManagersConnectorsRequestUpdatePaymentConnector CoinbaseCdp = new("CoinbaseCDP");

    public static readonly TypePaymentsManagersConnectorsRequestUpdatePaymentConnector StripePrivy = new("StripePrivy");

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
