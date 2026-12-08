using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RecommendationEvaluatorReference
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the evaluator.
    /// </summary>
    [JsonPropertyName("evaluatorArn")]
    public required string EvaluatorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
