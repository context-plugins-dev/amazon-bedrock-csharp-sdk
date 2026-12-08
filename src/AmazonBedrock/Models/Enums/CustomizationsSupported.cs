using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CustomizationsSupported>))]
public sealed class CustomizationsSupported : OpenStringEnum<CustomizationsSupported>
{
    private CustomizationsSupported(string value) : base(value)
    {
    }

    public static readonly CustomizationsSupported FineTuning = new("FINE_TUNING");

    public static readonly CustomizationsSupported ContinuedPreTraining = new("CONTINUED_PRE_TRAINING");

    public static readonly CustomizationsSupported Distillation = new("DISTILLATION");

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
