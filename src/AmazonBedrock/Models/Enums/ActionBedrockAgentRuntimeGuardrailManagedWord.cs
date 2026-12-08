using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action details for the managed word filter in the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockAgentRuntimeGuardrailManagedWord>))]
public sealed class ActionBedrockAgentRuntimeGuardrailManagedWord : OpenStringEnum<ActionBedrockAgentRuntimeGuardrailManagedWord>
{
    private ActionBedrockAgentRuntimeGuardrailManagedWord(string value) : base(value)
    {
    }

    public static readonly ActionBedrockAgentRuntimeGuardrailManagedWord Blocked = new("BLOCKED");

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
