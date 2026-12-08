using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentGuardrailConfiguration
{
    /// <summary>
    /// The unique identifier of the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailIdentifier")]
    public string? GuardrailIdentifier { get; init; }

    /// <summary>
    /// The version of the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailVersion")]
    public string? GuardrailVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
