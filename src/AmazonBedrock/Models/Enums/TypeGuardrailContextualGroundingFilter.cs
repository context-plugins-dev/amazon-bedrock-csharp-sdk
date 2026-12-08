using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The filter type details for the guardrails contextual grounding filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGuardrailContextualGroundingFilter>))]
public sealed class TypeGuardrailContextualGroundingFilter : OpenStringEnum<TypeGuardrailContextualGroundingFilter>
{
    private TypeGuardrailContextualGroundingFilter(string value) : base(value)
    {
    }

    public static readonly TypeGuardrailContextualGroundingFilter Grounding = new("GROUNDING");

    public static readonly TypeGuardrailContextualGroundingFilter Relevance = new("RELEVANCE");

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
