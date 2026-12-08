using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// A summary of all test findings, aggregated to provide an overall assessment of policy quality and correctness.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregatedTestFindingsResult>))]
public sealed class AggregatedTestFindingsResult : OpenStringEnum<AggregatedTestFindingsResult>
{
    private AggregatedTestFindingsResult(string value) : base(value)
    {
    }

    public static readonly AggregatedTestFindingsResult Valid = new("VALID");

    public static readonly AggregatedTestFindingsResult Invalid = new("INVALID");

    public static readonly AggregatedTestFindingsResult Satisfiable = new("SATISFIABLE");

    public static readonly AggregatedTestFindingsResult Impossible = new("IMPOSSIBLE");

    public static readonly AggregatedTestFindingsResult TranslationAmbiguous = new("TRANSLATION_AMBIGUOUS");

    public static readonly AggregatedTestFindingsResult TooComplex = new("TOO_COMPLEX");

    public static readonly AggregatedTestFindingsResult NoTranslation = new("NO_TRANSLATION");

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
