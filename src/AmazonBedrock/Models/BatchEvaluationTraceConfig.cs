using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BatchEvaluationTraceConfig
{
    /// <summary>
    /// The ARN of the completed batch evaluation to use as the trace source.
    /// </summary>
    [JsonPropertyName("batchEvaluationArn")]
    public required string BatchEvaluationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
