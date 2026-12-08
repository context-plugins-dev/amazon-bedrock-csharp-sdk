using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmznBedrockServiceTier>))]
public sealed class XAmznBedrockServiceTier : OpenStringEnum<XAmznBedrockServiceTier>
{
    private XAmznBedrockServiceTier(string value) : base(value)
    {
    }

    public static readonly XAmznBedrockServiceTier Priority = new("priority");

    public static readonly XAmznBedrockServiceTier Default = new("default");

    public static readonly XAmznBedrockServiceTier Flex = new("flex");

    public static readonly XAmznBedrockServiceTier Reserved = new("reserved");

    public TResult Match<TResult>(Func<TResult> onPriority,
        Func<TResult> onDefault,
        Func<TResult> onFlex,
        Func<TResult> onReserved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Priority => onPriority(),
            _ when this == Default => onDefault(),
            _ when this == Flex => onFlex(),
            _ when this == Reserved => onReserved(),
            _ => otherwise(Value)
        };

    public void Match(Action onPriority, Action onDefault, Action onFlex, Action onReserved, Action<string> otherwise)
    {
        if (this == Priority) onPriority();
        else if (this == Default) onDefault();
        else if (this == Flex) onFlex();
        else if (this == Reserved) onReserved();
        else otherwise(Value);
    }
}
