using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The vendor type for the payment credential provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderVendorVariantIkiorh>))]
public sealed class CredentialProviderVendorVariantIkiorh : OpenStringEnum<CredentialProviderVendorVariantIkiorh>
{
    private CredentialProviderVendorVariantIkiorh(string value) : base(value)
    {
    }

    public static readonly CredentialProviderVendorVariantIkiorh CoinbaseCdp = new("CoinbaseCDP");

    public static readonly CredentialProviderVendorVariantIkiorh StripePrivy = new("StripePrivy");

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
