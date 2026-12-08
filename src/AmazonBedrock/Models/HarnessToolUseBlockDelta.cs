using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessToolUseBlockDelta
{
    /// <summary>
    /// The partial JSON input for the tool call.
    /// </summary>
    [JsonPropertyName("input")]
    public required string Input
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
