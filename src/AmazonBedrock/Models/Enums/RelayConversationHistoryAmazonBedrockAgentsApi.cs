using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// A relay conversation history for the inline collaborator agent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RelayConversationHistoryAmazonBedrockAgentsApi>))]
public sealed class RelayConversationHistoryAmazonBedrockAgentsApi : OpenStringEnum<RelayConversationHistoryAmazonBedrockAgentsApi>
{
    private RelayConversationHistoryAmazonBedrockAgentsApi(string value) : base(value)
    {
    }

    public static readonly RelayConversationHistoryAmazonBedrockAgentsApi ToCollaborator = new("TO_COLLABORATOR");

    public static readonly RelayConversationHistoryAmazonBedrockAgentsApi Disabled = new("DISABLED");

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
