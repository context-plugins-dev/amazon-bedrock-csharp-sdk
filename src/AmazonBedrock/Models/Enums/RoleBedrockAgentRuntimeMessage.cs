using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The message's role.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleBedrockAgentRuntimeMessage>))]
public sealed class RoleBedrockAgentRuntimeMessage : OpenStringEnum<RoleBedrockAgentRuntimeMessage>
{
    private RoleBedrockAgentRuntimeMessage(string value) : base(value)
    {
    }

    public static readonly RoleBedrockAgentRuntimeMessage User = new("user");

    public static readonly RoleBedrockAgentRuntimeMessage Assistant = new("assistant");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onAssistant, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Assistant => onAssistant(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAssistant, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Assistant) onAssistant();
        else otherwise(Value);
    }
}
