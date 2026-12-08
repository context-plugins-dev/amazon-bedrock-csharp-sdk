using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationPrecomputedInferenceSource
{
    /// <summary>
    /// A label that identifies a model used in a model evaluation job where you provide your own inference response data.
    /// </summary>
    [JsonPropertyName("inferenceSourceIdentifier")]
    public required string InferenceSourceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
