using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action of the Guardrail filter to identify and remove PII.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockAgentRuntimeGuardrailPiiEntityFilter>))]
public sealed class ActionBedrockAgentRuntimeGuardrailPiiEntityFilter : OpenStringEnum<ActionBedrockAgentRuntimeGuardrailPiiEntityFilter>
{
    private ActionBedrockAgentRuntimeGuardrailPiiEntityFilter(string value) : base(value)
    {
    }

    public static readonly ActionBedrockAgentRuntimeGuardrailPiiEntityFilter Blocked = new("BLOCKED");

    public static readonly ActionBedrockAgentRuntimeGuardrailPiiEntityFilter Anonymized = new("ANONYMIZED");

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
