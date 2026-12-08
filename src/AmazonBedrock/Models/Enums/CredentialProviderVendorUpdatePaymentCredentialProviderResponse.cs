using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The vendor type for the updated payment credential provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderVendorUpdatePaymentCredentialProviderResponse>))]
public sealed class CredentialProviderVendorUpdatePaymentCredentialProviderResponse : OpenStringEnum<CredentialProviderVendorUpdatePaymentCredentialProviderResponse>
{
    private CredentialProviderVendorUpdatePaymentCredentialProviderResponse(string value) : base(value)
    {
    }

    public static readonly CredentialProviderVendorUpdatePaymentCredentialProviderResponse CoinbaseCdp = new(
        "CoinbaseCDP");

    public static readonly CredentialProviderVendorUpdatePaymentCredentialProviderResponse StripePrivy = new(
        "StripePrivy");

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
