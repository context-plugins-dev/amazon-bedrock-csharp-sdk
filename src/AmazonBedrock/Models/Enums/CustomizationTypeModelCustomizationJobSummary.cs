using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to carry out continued pre-training of a model or whether to fine-tune it. For more information, see Custom models.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomizationTypeModelCustomizationJobSummary>))]
public sealed class CustomizationTypeModelCustomizationJobSummary : OpenStringEnum<CustomizationTypeModelCustomizationJobSummary>
{
    private CustomizationTypeModelCustomizationJobSummary(string value) : base(value)
    {
    }

    public static readonly CustomizationTypeModelCustomizationJobSummary FineTuning = new("FINE_TUNING");

    public static readonly CustomizationTypeModelCustomizationJobSummary ContinuedPreTraining = new(
        "CONTINUED_PRE_TRAINING");

    public static readonly CustomizationTypeModelCustomizationJobSummary Distillation = new("DISTILLATION");

    public static readonly CustomizationTypeModelCustomizationJobSummary ReinforcementFineTuning = new(
        "REINFORCEMENT_FINE_TUNING");

    public static readonly CustomizationTypeModelCustomizationJobSummary Imported = new("IMPORTED");

    public TResult Match<TResult>(Func<TResult> onFineTuning,
        Func<TResult> onContinuedPreTraining,
        Func<TResult> onDistillation,
        Func<TResult> onReinforcementFineTuning,
        Func<TResult> onImported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FineTuning => onFineTuning(),
            _ when this == ContinuedPreTraining => onContinuedPreTraining(),
            _ when this == Distillation => onDistillation(),
            _ when this == ReinforcementFineTuning => onReinforcementFineTuning(),
            _ when this == Imported => onImported(),
            _ => otherwise(Value)
        };

    public void Match(Action onFineTuning,
        Action onContinuedPreTraining,
        Action onDistillation,
        Action onReinforcementFineTuning,
        Action onImported,
        Action<string> otherwise)
    {
        if (this == FineTuning) onFineTuning();
        else if (this == ContinuedPreTraining) onContinuedPreTraining();
        else if (this == Distillation) onDistillation();
        else if (this == ReinforcementFineTuning) onReinforcementFineTuning();
        else if (this == Imported) onImported();
        else otherwise(Value);
    }
}
