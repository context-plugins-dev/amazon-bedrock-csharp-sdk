using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailConfigurationWithArn
{
    /// <summary>
    /// The unique identifier for the guardrail.
    /// </summary>
    [JsonPropertyName("guardrailIdentifier")]
    public required string GuardrailIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the guardrail.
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
