using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AdvancedPromptOptimizationOutputConfig
{
    /// <summary>
    /// The S3 URI prefix where the optimization results will be written.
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
