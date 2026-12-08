using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The harmful category that the content filter is applied to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSexual>))]
public sealed class TypeSexual : OpenStringEnum<TypeSexual>
{
    private TypeSexual(string value) : base(value)
    {
    }

    public static readonly TypeSexual Sexual = new("SEXUAL");

    public static readonly TypeSexual Violence = new("VIOLENCE");

    public static readonly TypeSexual Hate = new("HATE");

    public static readonly TypeSexual Insults = new("INSULTS");

    public static readonly TypeSexual Misconduct = new("MISCONDUCT");

    public static readonly TypeSexual PromptAttack = new("PROMPT_ATTACK");

    public TResult Match<TResult>(Func<TResult> onSexual,
        Func<TResult> onViolence,
        Func<TResult> onHate,
        Func<TResult> onInsults,
        Func<TResult> onMisconduct,
        Func<TResult> onPromptAttack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sexual => onSexual(),
            _ when this == Violence => onViolence(),
            _ when this == Hate => onHate(),
            _ when this == Insults => onInsults(),
            _ when this == Misconduct => onMisconduct(),
            _ when this == PromptAttack => onPromptAttack(),
            _ => otherwise(Value)
        };

    public void Match(Action onSexual,
        Action onViolence,
        Action onHate,
        Action onInsults,
        Action onMisconduct,
        Action onPromptAttack,
        Action<string> otherwise)
    {
        if (this == Sexual) onSexual();
        else if (this == Violence) onViolence();
        else if (this == Hate) onHate();
        else if (this == Insults) onInsults();
        else if (this == Misconduct) onMisconduct();
        else if (this == PromptAttack) onPromptAttack();
        else otherwise(Value);
    }
}
