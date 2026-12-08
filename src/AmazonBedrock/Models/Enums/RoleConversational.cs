using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role of the participant in the conversation (for example, "user" or "assistant").
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleConversational>))]
public sealed class RoleConversational : OpenStringEnum<RoleConversational>
{
    private RoleConversational(string value) : base(value)
    {
    }

    public static readonly RoleConversational Assistant = new("ASSISTANT");

    public static readonly RoleConversational User = new("USER");

    public static readonly RoleConversational Tool = new("TOOL");

    public static readonly RoleConversational Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onAssistant,
        Func<TResult> onUser,
        Func<TResult> onTool,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assistant => onAssistant(),
            _ when this == User => onUser(),
            _ when this == Tool => onTool(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssistant, Action onUser, Action onTool, Action onOther, Action<string> otherwise)
    {
        if (this == Assistant) onAssistant();
        else if (this == User) onUser();
        else if (this == Tool) onTool();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
