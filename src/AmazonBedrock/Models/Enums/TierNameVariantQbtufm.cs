using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The tier that your guardrail uses for contextual grounding. Valid values include: CLASSIC tier – Provides established contextual grounding functionality supporting English, French, and Spanish languages. STANDARD tier – Provides a more robust solution than the CLASSIC tier, with support for reasoning, conversational content and more comprehensive language support. This tier requires that your guardrail use cross-Region inference.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TierNameVariantQbtufm>))]
public sealed class TierNameVariantQbtufm : OpenStringEnum<TierNameVariantQbtufm>
{
    private TierNameVariantQbtufm(string value) : base(value)
    {
    }

    public static readonly TierNameVariantQbtufm Classic = new("CLASSIC");

    public static readonly TierNameVariantQbtufm Standard = new("STANDARD");

    public TResult Match<TResult>(Func<TResult> onClassic, Func<TResult> onStandard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Classic => onClassic(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onClassic, Action onStandard, Action<string> otherwise)
    {
        if (this == Classic) onClassic();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
