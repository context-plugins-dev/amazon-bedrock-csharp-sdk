using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The content filter category that was evaluated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryGuardrailChecksContentFilterResultEntry>))]
public sealed class CategoryGuardrailChecksContentFilterResultEntry : OpenStringEnum<CategoryGuardrailChecksContentFilterResultEntry>
{
    private CategoryGuardrailChecksContentFilterResultEntry(string value) : base(value)
    {
    }

    public static readonly CategoryGuardrailChecksContentFilterResultEntry Violence = new("VIOLENCE");

    public static readonly CategoryGuardrailChecksContentFilterResultEntry Hate = new("HATE");

    public static readonly CategoryGuardrailChecksContentFilterResultEntry Sexual = new("SEXUAL");

    public static readonly CategoryGuardrailChecksContentFilterResultEntry Misconduct = new("MISCONDUCT");

    public static readonly CategoryGuardrailChecksContentFilterResultEntry Insults = new("INSULTS");

    public TResult Match<TResult>(Func<TResult> onViolence,
        Func<TResult> onHate,
        Func<TResult> onSexual,
        Func<TResult> onMisconduct,
        Func<TResult> onInsults,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Violence => onViolence(),
            _ when this == Hate => onHate(),
            _ when this == Sexual => onSexual(),
            _ when this == Misconduct => onMisconduct(),
            _ when this == Insults => onInsults(),
            _ => otherwise(Value)
        };

    public void Match(Action onViolence,
        Action onHate,
        Action onSexual,
        Action onMisconduct,
        Action onInsults,
        Action<string> otherwise)
    {
        if (this == Violence) onViolence();
        else if (this == Hate) onHate();
        else if (this == Sexual) onSexual();
        else if (this == Misconduct) onMisconduct();
        else if (this == Insults) onInsults();
        else otherwise(Value);
    }
}
