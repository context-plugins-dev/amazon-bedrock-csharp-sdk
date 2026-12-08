using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SystemPromptRecommendationConfig
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("systemPrompt")]
    public required SystemPromptConfig SystemPrompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("agentTraces")]
    public required AgentTracesConfig AgentTraces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationConfig")]
    public RecommendationEvaluationConfig? EvaluationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
