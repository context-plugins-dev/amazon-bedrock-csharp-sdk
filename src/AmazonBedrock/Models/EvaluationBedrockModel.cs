using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationBedrockModel
{
    /// <summary>
    /// The ARN of the Amazon Bedrock model or inference profile specified.
    /// </summary>
    [JsonPropertyName("modelIdentifier")]
    public required string ModelIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Each Amazon Bedrock support different inference parameters that change how the model behaves during inference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceParams")]
    public string? InferenceParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performanceConfig")]
    public PerformanceConfiguration? PerformanceConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
