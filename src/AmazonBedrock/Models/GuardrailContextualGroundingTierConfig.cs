using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailContextualGroundingTierConfig
{
    /// <summary>
    /// The tier that your guardrail uses for contextual grounding. Valid values include: CLASSIC tier – Provides established contextual grounding functionality supporting English, French, and Spanish languages. STANDARD tier – Provides a more robust solution than the CLASSIC tier, with support for reasoning, conversational content and more comprehensive language support. This tier requires that your guardrail use cross-Region inference.
    /// </summary>
    [JsonPropertyName("tierName")]
    public required TierNameVariantQbtufm TierName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
