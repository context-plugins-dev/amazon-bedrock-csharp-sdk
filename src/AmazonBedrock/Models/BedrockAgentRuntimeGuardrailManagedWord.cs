using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeGuardrailManagedWord
{
    /// <summary>
    /// The match details for the managed word filter in the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("match")]
    public string? Match { get; init; }

    /// <summary>
    /// The type details for the managed word filter in the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeBedrockAgentRuntimeGuardrailManagedWord? Type { get; init; }

    /// <summary>
    /// The action details for the managed word filter in the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public ActionBedrockAgentRuntimeGuardrailManagedWord? Action { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
