using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Selective guarding mode for system prompts."
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SystemEnum>))]
public sealed class SystemEnum : OpenStringEnum<SystemEnum>
{
    private SystemEnum(string value) : base(value)
    {
    }

    public static readonly SystemEnum Selective = new("SELECTIVE");

    public static readonly SystemEnum Comprehensive = new("COMPREHENSIVE");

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
