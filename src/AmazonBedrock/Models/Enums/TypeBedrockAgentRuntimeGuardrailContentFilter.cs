using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of content detected in the filter by the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBedrockAgentRuntimeGuardrailContentFilter>))]
public sealed class TypeBedrockAgentRuntimeGuardrailContentFilter : OpenStringEnum<TypeBedrockAgentRuntimeGuardrailContentFilter>
{
    private TypeBedrockAgentRuntimeGuardrailContentFilter(string value) : base(value)
    {
    }

    public static readonly TypeBedrockAgentRuntimeGuardrailContentFilter Insults = new("INSULTS");

    public static readonly TypeBedrockAgentRuntimeGuardrailContentFilter Hate = new("HATE");

    public static readonly TypeBedrockAgentRuntimeGuardrailContentFilter Sexual = new("SEXUAL");

    public static readonly TypeBedrockAgentRuntimeGuardrailContentFilter Violence = new("VIOLENCE");

    public static readonly TypeBedrockAgentRuntimeGuardrailContentFilter Misconduct = new("MISCONDUCT");

    public static readonly TypeBedrockAgentRuntimeGuardrailContentFilter PromptAttack = new("PROMPT_ATTACK");

    public TResult Match<TResult>(Func<TResult> onInsults,
        Func<TResult> onHate,
        Func<TResult> onSexual,
        Func<TResult> onViolence,
        Func<TResult> onMisconduct,
        Func<TResult> onPromptAttack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Insults => onInsults(),
            _ when this == Hate => onHate(),
            _ when this == Sexual => onSexual(),
            _ when this == Violence => onViolence(),
            _ when this == Misconduct => onMisconduct(),
            _ when this == PromptAttack => onPromptAttack(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsults,
        Action onHate,
        Action onSexual,
        Action onViolence,
        Action onMisconduct,
        Action onPromptAttack,
        Action<string> otherwise)
    {
        if (this == Insults) onInsults();
        else if (this == Hate) onHate();
        else if (this == Sexual) onSexual();
        else if (this == Violence) onViolence();
        else if (this == Misconduct) onMisconduct();
        else if (this == PromptAttack) onPromptAttack();
        else otherwise(Value);
    }
}
