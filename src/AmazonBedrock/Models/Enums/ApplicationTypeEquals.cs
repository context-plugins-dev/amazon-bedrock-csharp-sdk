using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ApplicationTypeEquals>))]
public sealed class ApplicationTypeEquals : OpenStringEnum<ApplicationTypeEquals>
{
    private ApplicationTypeEquals(string value) : base(value)
    {
    }

    public static readonly ApplicationTypeEquals ModelEvaluation = new("ModelEvaluation");

    public static readonly ApplicationTypeEquals RagEvaluation = new("RagEvaluation");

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
