using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The contextual grounding filter type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBedrockRuntimeGuardrailContextualGroundingFilter>))]
public sealed class TypeBedrockRuntimeGuardrailContextualGroundingFilter : OpenStringEnum<TypeBedrockRuntimeGuardrailContextualGroundingFilter>
{
    private TypeBedrockRuntimeGuardrailContextualGroundingFilter(string value) : base(value)
    {
    }

    public static readonly TypeBedrockRuntimeGuardrailContextualGroundingFilter Grounding = new("GROUNDING");

    public static readonly TypeBedrockRuntimeGuardrailContextualGroundingFilter Relevance = new("RELEVANCE");

    public TResult Match<TResult>(Func<TResult> onGrounding,
        Func<TResult> onRelevance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Grounding => onGrounding(),
            _ when this == Relevance => onRelevance(),
            _ => otherwise(Value)
        };

    public void Match(Action onGrounding, Action onRelevance, Action<string> otherwise)
    {
        if (this == Grounding) onGrounding();
        else if (this == Relevance) onRelevance();
        else otherwise(Value);
    }
}
