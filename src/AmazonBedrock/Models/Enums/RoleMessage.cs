using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role that the message plays in the message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleMessage>))]
public sealed class RoleMessage : OpenStringEnum<RoleMessage>
{
    private RoleMessage(string value) : base(value)
    {
    }

    public static readonly RoleMessage User = new("user");

    public static readonly RoleMessage Assistant = new("assistant");

    public static readonly RoleMessage System = new("system");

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
