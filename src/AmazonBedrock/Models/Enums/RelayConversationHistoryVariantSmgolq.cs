using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// A relay conversation history for the collaborator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RelayConversationHistoryVariantSmgolq>))]
public sealed class RelayConversationHistoryVariantSmgolq : OpenStringEnum<RelayConversationHistoryVariantSmgolq>
{
    private RelayConversationHistoryVariantSmgolq(string value) : base(value)
    {
    }

    public static readonly RelayConversationHistoryVariantSmgolq ToCollaborator = new("TO_COLLABORATOR");

    public static readonly RelayConversationHistoryVariantSmgolq Disabled = new("DISABLED");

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
