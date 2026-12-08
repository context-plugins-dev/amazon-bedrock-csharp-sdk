using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the automation stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamStatusAutomationStreamUpdate>))]
public sealed class StreamStatusAutomationStreamUpdate : OpenStringEnum<StreamStatusAutomationStreamUpdate>
{
    private StreamStatusAutomationStreamUpdate(string value) : base(value)
    {
    }

    public static readonly StreamStatusAutomationStreamUpdate Enabled = new("ENABLED");

    public static readonly StreamStatusAutomationStreamUpdate Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
