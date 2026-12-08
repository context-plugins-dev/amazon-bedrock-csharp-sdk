using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action details for the regex filter used in the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockAgentRuntimeGuardrailRegexFilter>))]
public sealed class ActionBedrockAgentRuntimeGuardrailRegexFilter : OpenStringEnum<ActionBedrockAgentRuntimeGuardrailRegexFilter>
{
    private ActionBedrockAgentRuntimeGuardrailRegexFilter(string value) : base(value)
    {
    }

    public static readonly ActionBedrockAgentRuntimeGuardrailRegexFilter Blocked = new("BLOCKED");

    public static readonly ActionBedrockAgentRuntimeGuardrailRegexFilter Anonymized = new("ANONYMIZED");

    public TResult Match<TResult>(Func<TResult> onBlocked,
        Func<TResult> onAnonymized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blocked => onBlocked(),
            _ when this == Anonymized => onAnonymized(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlocked, Action onAnonymized, Action<string> otherwise)
    {
        if (this == Blocked) onBlocked();
        else if (this == Anonymized) onAnonymized();
        else otherwise(Value);
    }
}
