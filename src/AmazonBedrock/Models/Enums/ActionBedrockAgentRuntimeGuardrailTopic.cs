using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action details on a specific topic in the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockAgentRuntimeGuardrailTopic>))]
public sealed class ActionBedrockAgentRuntimeGuardrailTopic : OpenStringEnum<ActionBedrockAgentRuntimeGuardrailTopic>
{
    private ActionBedrockAgentRuntimeGuardrailTopic(string value) : base(value)
    {
    }

    public static readonly ActionBedrockAgentRuntimeGuardrailTopic Blocked = new("BLOCKED");

    public TResult Match<TResult>(Func<TResult> onBlocked, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blocked => onBlocked(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlocked, Action<string> otherwise)
    {
        if (this == Blocked) onBlocked();
        else otherwise(Value);
    }
}
