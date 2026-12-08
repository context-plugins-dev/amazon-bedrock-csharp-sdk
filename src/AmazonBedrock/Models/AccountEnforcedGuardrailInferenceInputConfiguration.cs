using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AccountEnforcedGuardrailInferenceInputConfiguration
{
    /// <summary>
    /// Identifier for the guardrail, could be the ID or the ARN.
    /// </summary>
    [JsonPropertyName("guardrailIdentifier")]
    public required string GuardrailIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Numerical guardrail version.
    /// </summary>
    [JsonPropertyName("guardrailVersion")]
    public required string GuardrailVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectiveContentGuarding")]
    public SelectiveContentGuarding? SelectiveContentGuarding { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelEnforcement")]
    public ModelEnforcement? ModelEnforcement { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
