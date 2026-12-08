using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the metadata value is extracted by the LLM or passed through deterministically from the event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExtractionType>))]
public sealed class ExtractionType : OpenStringEnum<ExtractionType>
{
    private ExtractionType(string value) : base(value)
    {
    }

    public static readonly ExtractionType LlmInferred = new("LLM_INFERRED");

    public static readonly ExtractionType StrictlyConsistent = new("STRICTLY_CONSISTENT");

    public TResult Match<TResult>(Func<TResult> onLlmInferred,
        Func<TResult> onStrictlyConsistent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LlmInferred => onLlmInferred(),
            _ when this == StrictlyConsistent => onStrictlyConsistent(),
            _ => otherwise(Value)
        };

    public void Match(Action onLlmInferred, Action onStrictlyConsistent, Action<string> otherwise)
    {
        if (this == LlmInferred) onLlmInferred();
        else if (this == StrictlyConsistent) onStrictlyConsistent();
        else otherwise(Value);
    }
}
