using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EnforcedGuardrailsConfigurationRequest
{
    /// <summary>
    /// Unique ID for the account enforced configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configId")]
    public string? ConfigId { get; init; }

    [JsonPropertyName("guardrailInferenceConfig")]
    public required AccountEnforcedGuardrailInferenceInputConfiguration GuardrailInferenceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
