using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action placed on the content by the Guardrail filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockAgentRuntimeGuardrailContentFilter>))]
public sealed class ActionBedrockAgentRuntimeGuardrailContentFilter : OpenStringEnum<ActionBedrockAgentRuntimeGuardrailContentFilter>
{
    private ActionBedrockAgentRuntimeGuardrailContentFilter(string value) : base(value)
    {
    }

    public static readonly ActionBedrockAgentRuntimeGuardrailContentFilter Blocked = new("BLOCKED");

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
