using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of evaluator, indicating whether it is a built-in evaluator provided by the service or a custom evaluator created by the user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluatorType>))]
public sealed class EvaluatorType : OpenStringEnum<EvaluatorType>
{
    private EvaluatorType(string value) : base(value)
    {
    }

    public static readonly EvaluatorType Builtin = new("Builtin");

    public static readonly EvaluatorType ThirdParty = new("ThirdParty");

    public static readonly EvaluatorType Custom = new("Custom");

    public static readonly EvaluatorType CustomCode = new("CustomCode");

    public static readonly EvaluatorType CustomDerived = new("CustomDerived");

    public TResult Match<TResult>(Func<TResult> onBuiltin,
        Func<TResult> onThirdParty,
        Func<TResult> onCustom,
        Func<TResult> onCustomCode,
        Func<TResult> onCustomDerived,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Builtin => onBuiltin(),
            _ when this == ThirdParty => onThirdParty(),
            _ when this == Custom => onCustom(),
            _ when this == CustomCode => onCustomCode(),
            _ when this == CustomDerived => onCustomDerived(),
            _ => otherwise(Value)
        };

    public void Match(Action onBuiltin,
        Action onThirdParty,
        Action onCustom,
        Action onCustomCode,
        Action onCustomDerived,
        Action<string> otherwise)
    {
        if (this == Builtin) onBuiltin();
        else if (this == ThirdParty) onThirdParty();
        else if (this == Custom) onCustom();
        else if (this == CustomCode) onCustomCode();
        else if (this == CustomDerived) onCustomDerived();
        else otherwise(Value);
    }
}
