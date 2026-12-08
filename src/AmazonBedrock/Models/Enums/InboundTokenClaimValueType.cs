using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the claim value to check for. Use STRING if you want to find an exact match to a string you define. Use STRING_ARRAY if you want to fnd a match to at least one value in an array you define.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InboundTokenClaimValueType>))]
public sealed class InboundTokenClaimValueType : OpenStringEnum<InboundTokenClaimValueType>
{
    private InboundTokenClaimValueType(string value) : base(value)
    {
    }

    public static readonly InboundTokenClaimValueType String = new("STRING");

    public static readonly InboundTokenClaimValueType StringArray = new("STRING_ARRAY");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onStringArray,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == StringArray => onStringArray(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onStringArray, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == StringArray) onStringArray();
        else otherwise(Value);
    }
}
