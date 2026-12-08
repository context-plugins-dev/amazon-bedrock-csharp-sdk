using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the evaluation job is for evaluating a model or evaluating a knowledge base (retrieval and response generation).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationType>))]
public sealed class ApplicationType : OpenStringEnum<ApplicationType>
{
    private ApplicationType(string value) : base(value)
    {
    }

    public static readonly ApplicationType ModelEvaluation = new("ModelEvaluation");

    public static readonly ApplicationType RagEvaluation = new("RagEvaluation");

    public TResult Match<TResult>(Func<TResult> onModelEvaluation,
        Func<TResult> onRagEvaluation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ModelEvaluation => onModelEvaluation(),
            _ when this == RagEvaluation => onRagEvaluation(),
            _ => otherwise(Value)
        };

    public void Match(Action onModelEvaluation, Action onRagEvaluation, Action<string> otherwise)
    {
        if (this == ModelEvaluation) onModelEvaluation();
        else if (this == RagEvaluation) onRagEvaluation();
        else otherwise(Value);
    }
}
