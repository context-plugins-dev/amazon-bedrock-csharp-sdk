using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Contains information if user confirmation is required to invoke the function.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequireConfirmation>))]
public sealed class RequireConfirmation : OpenStringEnum<RequireConfirmation>
{
    private RequireConfirmation(string value) : base(value)
    {
    }

    public static readonly RequireConfirmation Enabled = new("ENABLED");

    public static readonly RequireConfirmation Disabled = new("DISABLED");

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
