using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailManagedWord
{
    /// <summary>
    /// The match for the managed word.
    /// </summary>
    [JsonPropertyName("match")]
    public required string Match
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type for the managed word.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "PROFANITY";

    /// <summary>
    /// The action for the managed word.
    /// </summary>
    [JsonPropertyName("action")]
    public required ActionGuardrailManagedWord Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether managed word content that breaches the guardrail configuration is detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detected")]
    public bool? Detected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
