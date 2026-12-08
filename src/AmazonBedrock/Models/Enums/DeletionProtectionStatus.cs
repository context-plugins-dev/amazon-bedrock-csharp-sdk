using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Enable or disable deletion protection for the connector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeletionProtectionStatus>))]
public sealed class DeletionProtectionStatus : OpenStringEnum<DeletionProtectionStatus>
{
    private DeletionProtectionStatus(string value) : base(value)
    {
    }

    public static readonly DeletionProtectionStatus Enabled = new("ENABLED");

    public static readonly DeletionProtectionStatus Disabled = new("DISABLED");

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
