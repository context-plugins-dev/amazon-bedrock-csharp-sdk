using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Selective guarding mode for user messages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Messages>))]
public sealed class Messages : OpenStringEnum<Messages>
{
    private Messages(string value) : base(value)
    {
    }

    public static readonly Messages Selective = new("SELECTIVE");

    public static readonly Messages Comprehensive = new("COMPREHENSIVE");

    public TResult Match<TResult>(Func<TResult> onSelective,
        Func<TResult> onComprehensive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Selective => onSelective(),
            _ when this == Comprehensive => onComprehensive(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelective, Action onComprehensive, Action<string> otherwise)
    {
        if (this == Selective) onSelective();
        else if (this == Comprehensive) onComprehensive();
        else otherwise(Value);
    }
}
