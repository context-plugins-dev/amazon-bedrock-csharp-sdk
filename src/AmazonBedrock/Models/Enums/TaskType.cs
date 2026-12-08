using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The the type of task you want to evaluate for your evaluation job. This applies only to model evaluation jobs and is ignored for knowledge base evaluation jobs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskType>))]
public sealed class TaskType : OpenStringEnum<TaskType>
{
    private TaskType(string value) : base(value)
    {
    }

    public static readonly TaskType Summarization = new("Summarization");

    public static readonly TaskType Classification = new("Classification");

    public static readonly TaskType QuestionAndAnswer = new("QuestionAndAnswer");

    public static readonly TaskType Generation = new("Generation");

    public static readonly TaskType Custom = new("Custom");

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
