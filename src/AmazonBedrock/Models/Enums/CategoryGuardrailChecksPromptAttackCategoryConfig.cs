using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The prompt attack category to evaluate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryGuardrailChecksPromptAttackCategoryConfig>))]
public sealed class CategoryGuardrailChecksPromptAttackCategoryConfig : OpenStringEnum<CategoryGuardrailChecksPromptAttackCategoryConfig>
{
    private CategoryGuardrailChecksPromptAttackCategoryConfig(string value) : base(value)
    {
    }

    public static readonly CategoryGuardrailChecksPromptAttackCategoryConfig Jailbreak = new("JAILBREAK");

    public static readonly CategoryGuardrailChecksPromptAttackCategoryConfig PromptInjection = new("PROMPT_INJECTION");

    public static readonly CategoryGuardrailChecksPromptAttackCategoryConfig PromptLeakage = new("PROMPT_LEAKAGE");

    public TResult Match<TResult>(Func<TResult> onJailbreak,
        Func<TResult> onPromptInjection,
        Func<TResult> onPromptLeakage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Jailbreak => onJailbreak(),
            _ when this == PromptInjection => onPromptInjection(),
            _ when this == PromptLeakage => onPromptLeakage(),
            _ => otherwise(Value)
        };

    public void Match(Action onJailbreak, Action onPromptInjection, Action onPromptLeakage, Action<string> otherwise)
    {
        if (this == Jailbreak) onJailbreak();
        else if (this == PromptInjection) onPromptInjection();
        else if (this == PromptLeakage) onPromptLeakage();
        else otherwise(Value);
    }
}
