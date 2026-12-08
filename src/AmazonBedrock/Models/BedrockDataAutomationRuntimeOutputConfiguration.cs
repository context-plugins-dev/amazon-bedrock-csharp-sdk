using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockDataAutomationRuntimeOutputConfiguration
{
    /// <summary>
    /// S3 uri.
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
