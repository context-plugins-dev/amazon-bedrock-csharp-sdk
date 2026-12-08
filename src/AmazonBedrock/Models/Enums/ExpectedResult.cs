using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The expected outcome when this scenario is evaluated against the policy (e.g., PASS, FAIL, VIOLATION).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpectedResult>))]
public sealed class ExpectedResult : OpenStringEnum<ExpectedResult>
{
    private ExpectedResult(string value) : base(value)
    {
    }

    public static readonly ExpectedResult Valid = new("VALID");

    public static readonly ExpectedResult Invalid = new("INVALID");

    public static readonly ExpectedResult Satisfiable = new("SATISFIABLE");

    public static readonly ExpectedResult Impossible = new("IMPOSSIBLE");

    public static readonly ExpectedResult TranslationAmbiguous = new("TRANSLATION_AMBIGUOUS");

    public static readonly ExpectedResult TooComplex = new("TOO_COMPLEX");

    public static readonly ExpectedResult NoTranslation = new("NO_TRANSLATION");

    public TResult Match<TResult>(Func<TResult> onValid,
        Func<TResult> onInvalid,
        Func<TResult> onSatisfiable,
        Func<TResult> onImpossible,
        Func<TResult> onTranslationAmbiguous,
        Func<TResult> onTooComplex,
        Func<TResult> onNoTranslation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Valid => onValid(),
            _ when this == Invalid => onInvalid(),
            _ when this == Satisfiable => onSatisfiable(),
            _ when this == Impossible => onImpossible(),
            _ when this == TranslationAmbiguous => onTranslationAmbiguous(),
            _ when this == TooComplex => onTooComplex(),
            _ when this == NoTranslation => onNoTranslation(),
            _ => otherwise(Value)
        };

    public void Match(Action onValid,
        Action onInvalid,
        Action onSatisfiable,
        Action onImpossible,
        Action onTranslationAmbiguous,
        Action onTooComplex,
        Action onNoTranslation,
        Action<string> otherwise)
    {
        if (this == Valid) onValid();
        else if (this == Invalid) onInvalid();
        else if (this == Satisfiable) onSatisfiable();
        else if (this == Impossible) onImpossible();
        else if (this == TranslationAmbiguous) onTranslationAmbiguous();
        else if (this == TooComplex) onTooComplex();
        else if (this == NoTranslation) onNoTranslation();
        else otherwise(Value);
    }
}
