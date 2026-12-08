using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The filter details for the guardrails contextual grounding filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGuardrailContextualGroundingFilterConfig>))]
public sealed class TypeGuardrailContextualGroundingFilterConfig : OpenStringEnum<TypeGuardrailContextualGroundingFilterConfig>
{
    private TypeGuardrailContextualGroundingFilterConfig(string value) : base(value)
    {
    }

    public static readonly TypeGuardrailContextualGroundingFilterConfig Grounding = new("GROUNDING");

    public static readonly TypeGuardrailContextualGroundingFilterConfig Relevance = new("RELEVANCE");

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
