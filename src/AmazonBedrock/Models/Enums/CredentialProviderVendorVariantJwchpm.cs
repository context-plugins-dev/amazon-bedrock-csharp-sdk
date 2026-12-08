using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The vendor type for the payment credential provider (e.g., CoinbaseCDP, StripePrivy).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderVendorVariantJwchpm>))]
public sealed class CredentialProviderVendorVariantJwchpm : OpenStringEnum<CredentialProviderVendorVariantJwchpm>
{
    private CredentialProviderVendorVariantJwchpm(string value) : base(value)
    {
    }

    public static readonly CredentialProviderVendorVariantJwchpm CoinbaseCdp = new("CoinbaseCDP");

    public static readonly CredentialProviderVendorVariantJwchpm StripePrivy = new("StripePrivy");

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
