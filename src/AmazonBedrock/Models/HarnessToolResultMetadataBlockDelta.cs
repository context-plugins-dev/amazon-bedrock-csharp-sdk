using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessToolResultMetadataBlockDelta
{
    /// <summary>
    /// The partial JSON-string fragment of the tool result metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public required string Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
