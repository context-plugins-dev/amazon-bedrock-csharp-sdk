using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ByCustomizationType>))]
public sealed class ByCustomizationType : OpenStringEnum<ByCustomizationType>
{
    private ByCustomizationType(string value) : base(value)
    {
    }

    public static readonly ByCustomizationType FineTuning = new("FINE_TUNING");

    public static readonly ByCustomizationType ContinuedPreTraining = new("CONTINUED_PRE_TRAINING");

    public static readonly ByCustomizationType Distillation = new("DISTILLATION");

    public TResult Match<TResult>(Func<TResult> onFineTuning,
        Func<TResult> onContinuedPreTraining,
        Func<TResult> onDistillation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FineTuning => onFineTuning(),
            _ when this == ContinuedPreTraining => onContinuedPreTraining(),
            _ when this == Distillation => onDistillation(),
            _ => otherwise(Value)
        };

    public void Match(Action onFineTuning,
        Action onContinuedPreTraining,
        Action onDistillation,
        Action<string> otherwise)
    {
        if (this == FineTuning) onFineTuning();
        else if (this == ContinuedPreTraining) onContinuedPreTraining();
        else if (this == Distillation) onDistillation();
        else otherwise(Value);
    }
}
