using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action the guardrail should take when it intervenes on a topic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockRuntimeGuardrailTopic>))]
public sealed class ActionBedrockRuntimeGuardrailTopic : OpenStringEnum<ActionBedrockRuntimeGuardrailTopic>
{
    private ActionBedrockRuntimeGuardrailTopic(string value) : base(value)
    {
    }

    public static readonly ActionBedrockRuntimeGuardrailTopic Blocked = new("BLOCKED");

    public static readonly ActionBedrockRuntimeGuardrailTopic None = new("NONE");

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
