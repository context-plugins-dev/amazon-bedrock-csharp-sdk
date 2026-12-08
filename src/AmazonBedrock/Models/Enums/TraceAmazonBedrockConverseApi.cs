using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The trace behavior for the guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TraceAmazonBedrockConverseApi>))]
public sealed class TraceAmazonBedrockConverseApi : OpenStringEnum<TraceAmazonBedrockConverseApi>
{
    private TraceAmazonBedrockConverseApi(string value) : base(value)
    {
    }

    public static readonly TraceAmazonBedrockConverseApi Enabled = new("enabled");

    public static readonly TraceAmazonBedrockConverseApi Disabled = new("disabled");

    public static readonly TraceAmazonBedrockConverseApi EnabledFull = new("enabled_full");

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
