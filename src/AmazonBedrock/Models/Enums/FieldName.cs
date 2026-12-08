using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The instruction field this entry is about. Present on review rejections of a specific field; absent when the failure applies to the whole review, because a client-side execution failure or a service fault has no single field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FieldName>))]
public sealed class FieldName : OpenStringEnum<FieldName>
{
    private FieldName(string value) : base(value)
    {
    }

    public static readonly FieldName RetrievalGuidance = new("RETRIEVAL_GUIDANCE");

    public static readonly FieldName Persona = new("PERSONA");

    public static readonly FieldName AnswerFormat = new("ANSWER_FORMAT");

    public static readonly FieldName AnswerPolicy = new("ANSWER_POLICY");

    public TResult Match<TResult>(Func<TResult> onRetrievalGuidance,
        Func<TResult> onPersona,
        Func<TResult> onAnswerFormat,
        Func<TResult> onAnswerPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RetrievalGuidance => onRetrievalGuidance(),
            _ when this == Persona => onPersona(),
            _ when this == AnswerFormat => onAnswerFormat(),
            _ when this == AnswerPolicy => onAnswerPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetrievalGuidance,
        Action onPersona,
        Action onAnswerFormat,
        Action onAnswerPolicy,
        Action<string> otherwise)
    {
        if (this == RetrievalGuidance) onRetrievalGuidance();
        else if (this == Persona) onPersona();
        else if (this == AnswerFormat) onAnswerFormat();
        else if (this == AnswerPolicy) onAnswerPolicy();
        else otherwise(Value);
    }
}
