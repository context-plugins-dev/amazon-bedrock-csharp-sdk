using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LlmAsAJudgeEvaluatorConfig
{
    /// <summary>
    /// The evaluation instructions that guide the language model in assessing agent performance, including criteria and evaluation guidelines.
    /// </summary>
    [JsonPropertyName("instructions")]
    public required string Instructions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("ratingScale")]
    public required RatingScale RatingScale
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("modelConfig")]
    public required BedrockAgentcoreControlEvaluatorModelConfig ModelConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
