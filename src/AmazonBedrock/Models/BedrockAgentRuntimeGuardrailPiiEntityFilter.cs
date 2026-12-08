using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeGuardrailPiiEntityFilter
{
    /// <summary>
    /// The type of PII the Guardrail filter has identified and removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeBedrockAgentRuntimeGuardrailPiiEntityFilter? Type { get; init; }

    /// <summary>
    /// The match to settings in the Guardrail filter to identify and remove PII.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("match")]
    public string? Match { get; init; }

    /// <summary>
    /// The action of the Guardrail filter to identify and remove PII.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public ActionBedrockAgentRuntimeGuardrailPiiEntityFilter? Action { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
