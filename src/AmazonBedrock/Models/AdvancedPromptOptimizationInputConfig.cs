using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AdvancedPromptOptimizationInputConfig
{
    /// <summary>
    /// The S3 URI of the JSONL input file containing prompt templates and evaluation samples.
    /// </summary>
    [JsonPropertyName("s3Uri")]
    public required string S3Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
