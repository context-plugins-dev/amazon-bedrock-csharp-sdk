using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The collaborator's relay conversation history.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RelayConversationHistory>))]
public sealed class RelayConversationHistory : OpenStringEnum<RelayConversationHistory>
{
    private RelayConversationHistory(string value) : base(value)
    {
    }

    public static readonly RelayConversationHistory ToCollaborator = new("TO_COLLABORATOR");

    public static readonly RelayConversationHistory Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onToCollaborator,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ToCollaborator => onToCollaborator(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onToCollaborator, Action onDisabled, Action<string> otherwise)
    {
        if (this == ToCollaborator) onToCollaborator();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
