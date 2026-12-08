using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmznBedrockTrace>))]
public sealed class XAmznBedrockTrace : OpenStringEnum<XAmznBedrockTrace>
{
    private XAmznBedrockTrace(string value) : base(value)
    {
    }

    public static readonly XAmznBedrockTrace Enabled = new("ENABLED");

    public static readonly XAmznBedrockTrace Disabled = new("DISABLED");

    public static readonly XAmznBedrockTrace EnabledFull = new("ENABLED_FULL");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onEnabledFull,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == EnabledFull => onEnabledFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onEnabledFull, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == EnabledFull) onEnabledFull();
        else otherwise(Value);
    }
}
