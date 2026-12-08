using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The customization type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomizationTypeModelCustomizationJobsRequest>))]
public sealed class CustomizationTypeModelCustomizationJobsRequest : OpenStringEnum<CustomizationTypeModelCustomizationJobsRequest>
{
    private CustomizationTypeModelCustomizationJobsRequest(string value) : base(value)
    {
    }

    public static readonly CustomizationTypeModelCustomizationJobsRequest FineTuning = new("FINE_TUNING");

    public static readonly CustomizationTypeModelCustomizationJobsRequest ContinuedPreTraining = new(
        "CONTINUED_PRE_TRAINING");

    public static readonly CustomizationTypeModelCustomizationJobsRequest Distillation = new("DISTILLATION");

    public static readonly CustomizationTypeModelCustomizationJobsRequest ReinforcementFineTuning = new(
        "REINFORCEMENT_FINE_TUNING");

    public static readonly CustomizationTypeModelCustomizationJobsRequest Imported = new("IMPORTED");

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
