using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The kind of evaluator resource. Valid values: Builtin – An Amazon Web Services-managed global evaluator. ThirdParty – An Amazon Web Services-managed global evaluator from a third-party provider. Custom – A customer-created evaluator. CustomCode – A customer-created code-based evaluator. CustomDerived – A customer-created evaluator derived from an existing base evaluator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluatorTypeGetEvaluatorResponse>))]
public sealed class EvaluatorTypeGetEvaluatorResponse : OpenStringEnum<EvaluatorTypeGetEvaluatorResponse>
{
    private EvaluatorTypeGetEvaluatorResponse(string value) : base(value)
    {
    }

    public static readonly EvaluatorTypeGetEvaluatorResponse Builtin = new("Builtin");

    public static readonly EvaluatorTypeGetEvaluatorResponse ThirdParty = new("ThirdParty");

    public static readonly EvaluatorTypeGetEvaluatorResponse Custom = new("Custom");

    public static readonly EvaluatorTypeGetEvaluatorResponse CustomCode = new("CustomCode");

    public static readonly EvaluatorTypeGetEvaluatorResponse CustomDerived = new("CustomDerived");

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
