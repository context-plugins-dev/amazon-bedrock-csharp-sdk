using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockRuntimeGuardrailContentFilterAmazonBedrockOperationsApi
{
    /// <summary>
    /// The guardrail type.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeBedrockRuntimeGuardrailContentFilter Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The guardrail confidence.
    /// </summary>
    [JsonPropertyName("confidence")]
    public required ConfidenceAmazonBedrockConverseApi Confidence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The filter strength setting for the guardrail content filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterStrength")]
    public FilterStrength? FilterStrength { get; init; }

    /// <summary>
    /// The guardrail action.
    /// </summary>
    [JsonPropertyName("action")]
    public required ActionBedrockRuntimeGuardrailContentFilter Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether content that breaches the guardrail configuration is detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detected")]
    public bool? Detected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
