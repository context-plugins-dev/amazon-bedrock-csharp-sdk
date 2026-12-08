using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of payment processed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentType>))]
public sealed class PaymentType : OpenStringEnum<PaymentType>
{
    private PaymentType(string value) : base(value)
    {
    }

    public static readonly PaymentType CryptoX402 = new("CRYPTO_X402");

    public static readonly PaymentType Mpp = new("MPP");

    public TResult Match<TResult>(Func<TResult> onCryptoX402, Func<TResult> onMpp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CryptoX402 => onCryptoX402(),
            _ when this == Mpp => onMpp(),
            _ => otherwise(Value)
        };

    public void Match(Action onCryptoX402, Action onMpp, Action<string> otherwise)
    {
        if (this == CryptoX402) onCryptoX402();
        else if (this == Mpp) onMpp();
        else otherwise(Value);
    }
}
