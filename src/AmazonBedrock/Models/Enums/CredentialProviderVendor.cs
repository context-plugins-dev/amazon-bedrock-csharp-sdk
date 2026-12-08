using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The vendor type for the created payment credential provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderVendor>))]
public sealed class CredentialProviderVendor : OpenStringEnum<CredentialProviderVendor>
{
    private CredentialProviderVendor(string value) : base(value)
    {
    }

    public static readonly CredentialProviderVendor CoinbaseCdp = new("CoinbaseCDP");

    public static readonly CredentialProviderVendor StripePrivy = new("StripePrivy");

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
