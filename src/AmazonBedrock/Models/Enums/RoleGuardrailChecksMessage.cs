using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role of the message sender.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleGuardrailChecksMessage>))]
public sealed class RoleGuardrailChecksMessage : OpenStringEnum<RoleGuardrailChecksMessage>
{
    private RoleGuardrailChecksMessage(string value) : base(value)
    {
    }

    public static readonly RoleGuardrailChecksMessage User = new("user");

    public static readonly RoleGuardrailChecksMessage Assistant = new("assistant");

    public static readonly RoleGuardrailChecksMessage System = new("system");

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
