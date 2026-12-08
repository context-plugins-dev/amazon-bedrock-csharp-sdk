using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role for the message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleMessageStartEvent>))]
public sealed class RoleMessageStartEvent : OpenStringEnum<RoleMessageStartEvent>
{
    private RoleMessageStartEvent(string value) : base(value)
    {
    }

    public static readonly RoleMessageStartEvent User = new("user");

    public static readonly RoleMessageStartEvent Assistant = new("assistant");

    public static readonly RoleMessageStartEvent System = new("system");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onAssistant,
        Func<TResult> onSystem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Assistant => onAssistant(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAssistant, Action onSystem, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Assistant) onAssistant();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
