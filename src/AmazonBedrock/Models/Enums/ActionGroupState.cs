using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the action group is available for the agent to invoke or not when sending an InvokeAgent request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGroupState>))]
public sealed class ActionGroupState : OpenStringEnum<ActionGroupState>
{
    private ActionGroupState(string value) : base(value)
    {
    }

    public static readonly ActionGroupState Enabled = new("ENABLED");

    public static readonly ActionGroupState Disabled = new("DISABLED");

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
