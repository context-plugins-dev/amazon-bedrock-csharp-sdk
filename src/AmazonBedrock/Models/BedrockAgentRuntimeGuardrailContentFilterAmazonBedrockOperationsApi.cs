using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeGuardrailContentFilterAmazonBedrockOperationsApi
{
    /// <summary>
    /// The type of content detected in the filter by the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeBedrockAgentRuntimeGuardrailContentFilter? Type { get; init; }

    /// <summary>
    /// The confidence level regarding the content detected in the filter by the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    public ConfidenceBedrockAgentRuntimeGuardrailContentFilter? Confidence { get; init; }

    /// <summary>
    /// The action placed on the content by the Guardrail filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public ActionBedrockAgentRuntimeGuardrailContentFilter? Action { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
