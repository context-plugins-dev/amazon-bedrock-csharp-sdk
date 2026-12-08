using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action performed by the guardrails contextual grounding filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockRuntimeGuardrailContextualGroundingFilter>))]
public sealed class ActionBedrockRuntimeGuardrailContextualGroundingFilter : OpenStringEnum<ActionBedrockRuntimeGuardrailContextualGroundingFilter>
{
    private ActionBedrockRuntimeGuardrailContextualGroundingFilter(string value) : base(value)
    {
    }

    public static readonly ActionBedrockRuntimeGuardrailContextualGroundingFilter Blocked = new("BLOCKED");

    public static readonly ActionBedrockRuntimeGuardrailContextualGroundingFilter None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBlocked, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blocked => onBlocked(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlocked, Action onNone, Action<string> otherwise)
    {
        if (this == Blocked) onBlocked();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
