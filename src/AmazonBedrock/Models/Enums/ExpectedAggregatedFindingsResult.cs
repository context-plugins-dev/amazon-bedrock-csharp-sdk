using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The expected results of the generated test case. Possible values include: VALID - The claims are true. The claims are implied by the premises and the Automated Reasoning policy. Given the Automated Reasoning policy and premises, it is not possible for these claims to be false. In other words, there are no alternative answers that are true that contradict the claims. INVALID - The claims are false. The claims are not implied by the premises and Automated Reasoning policy. Furthermore, there exists different claims that are consistent with the premises and Automated Reasoning policy. SATISFIABLE
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpectedAggregatedFindingsResult>))]
public sealed class ExpectedAggregatedFindingsResult : OpenStringEnum<ExpectedAggregatedFindingsResult>
{
    private ExpectedAggregatedFindingsResult(string value) : base(value)
    {
    }

    public static readonly ExpectedAggregatedFindingsResult Valid = new("VALID");

    public static readonly ExpectedAggregatedFindingsResult Invalid = new("INVALID");

    public static readonly ExpectedAggregatedFindingsResult Satisfiable = new("SATISFIABLE");

    public static readonly ExpectedAggregatedFindingsResult Impossible = new("IMPOSSIBLE");

    public static readonly ExpectedAggregatedFindingsResult TranslationAmbiguous = new("TRANSLATION_AMBIGUOUS");

    public static readonly ExpectedAggregatedFindingsResult TooComplex = new("TOO_COMPLEX");

    public static readonly ExpectedAggregatedFindingsResult NoTranslation = new("NO_TRANSLATION");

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
