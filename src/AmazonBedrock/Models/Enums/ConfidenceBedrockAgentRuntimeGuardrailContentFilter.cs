using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The confidence level regarding the content detected in the filter by the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfidenceBedrockAgentRuntimeGuardrailContentFilter>))]
public sealed class ConfidenceBedrockAgentRuntimeGuardrailContentFilter : OpenStringEnum<ConfidenceBedrockAgentRuntimeGuardrailContentFilter>
{
    private ConfidenceBedrockAgentRuntimeGuardrailContentFilter(string value) : base(value)
    {
    }

    public static readonly ConfidenceBedrockAgentRuntimeGuardrailContentFilter None = new("NONE");

    public static readonly ConfidenceBedrockAgentRuntimeGuardrailContentFilter Low = new("LOW");

    public static readonly ConfidenceBedrockAgentRuntimeGuardrailContentFilter Medium = new("MEDIUM");

    public static readonly ConfidenceBedrockAgentRuntimeGuardrailContentFilter High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
