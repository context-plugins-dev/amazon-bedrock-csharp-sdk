using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockRuntimeGuardrailTopic
{
    /// <summary>
    /// The name for the guardrail.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type behavior that the guardrail should perform when the model detects the topic.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "DENY";

    /// <summary>
    /// The action the guardrail should take when it intervenes on a topic.
    /// </summary>
    [JsonPropertyName("action")]
    public required ActionBedrockRuntimeGuardrailTopic Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether topic content that breaches the guardrail configuration is detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detected")]
    public bool? Detected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
