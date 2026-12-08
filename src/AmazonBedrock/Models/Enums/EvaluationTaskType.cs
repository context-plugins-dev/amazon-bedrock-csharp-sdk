using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EvaluationTaskType>))]
public sealed class EvaluationTaskType : OpenStringEnum<EvaluationTaskType>
{
    private EvaluationTaskType(string value) : base(value)
    {
    }

    public static readonly EvaluationTaskType Summarization = new("Summarization");

    public static readonly EvaluationTaskType Classification = new("Classification");

    public static readonly EvaluationTaskType QuestionAndAnswer = new("QuestionAndAnswer");

    public static readonly EvaluationTaskType Generation = new("Generation");

    public static readonly EvaluationTaskType Custom = new("Custom");

    public TResult Match<TResult>(Func<TResult> onSummarization,
        Func<TResult> onClassification,
        Func<TResult> onQuestionAndAnswer,
        Func<TResult> onGeneration,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Summarization => onSummarization(),
            _ when this == Classification => onClassification(),
            _ when this == QuestionAndAnswer => onQuestionAndAnswer(),
            _ when this == Generation => onGeneration(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onSummarization,
        Action onClassification,
        Action onQuestionAndAnswer,
        Action onGeneration,
        Action onCustom,
        Action<string> otherwise)
    {
        if (this == Summarization) onSummarization();
        else if (this == Classification) onClassification();
        else if (this == QuestionAndAnswer) onQuestionAndAnswer();
        else if (this == Generation) onGeneration();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
