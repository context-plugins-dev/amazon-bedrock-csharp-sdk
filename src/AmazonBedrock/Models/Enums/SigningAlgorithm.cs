using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The algorithm used to sign the JWT client assertion. Valid values are RS256, PS256, and ES256.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SigningAlgorithm>))]
public sealed class SigningAlgorithm : OpenStringEnum<SigningAlgorithm>
{
    private SigningAlgorithm(string value) : base(value)
    {
    }

    public static readonly SigningAlgorithm Rs256 = new("RS256");

    public static readonly SigningAlgorithm Ps256 = new("PS256");

    public static readonly SigningAlgorithm Es256 = new("ES256");

    public TResult Match<TResult>(Func<TResult> onRs256,
        Func<TResult> onPs256,
        Func<TResult> onEs256,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rs256 => onRs256(),
            _ when this == Ps256 => onPs256(),
            _ when this == Es256 => onEs256(),
            _ => otherwise(Value)
        };

    public void Match(Action onRs256, Action onPs256, Action onEs256, Action<string> otherwise)
    {
        if (this == Rs256) onRs256();
        else if (this == Ps256) onPs256();
        else if (this == Es256) onEs256();
        else otherwise(Value);
    }
}
