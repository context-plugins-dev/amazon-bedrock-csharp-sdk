using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveBedrockGuardrailConfiguration
{
    /// <summary>
    /// The unique identifier of the guardrail.
    /// </summary>
    [JsonPropertyName("guardrailId")]
    public required string GuardrailId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the guardrail to use.
    /// </summary>
    [JsonPropertyName("guardrailVersion")]
    public required string GuardrailVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
