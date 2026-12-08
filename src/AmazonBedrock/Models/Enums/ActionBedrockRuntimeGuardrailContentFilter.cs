using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The guardrail action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockRuntimeGuardrailContentFilter>))]
public sealed class ActionBedrockRuntimeGuardrailContentFilter : OpenStringEnum<ActionBedrockRuntimeGuardrailContentFilter>
{
    private ActionBedrockRuntimeGuardrailContentFilter(string value) : base(value)
    {
    }

    public static readonly ActionBedrockRuntimeGuardrailContentFilter Blocked = new("BLOCKED");

    public static readonly ActionBedrockRuntimeGuardrailContentFilter None = new("NONE");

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
