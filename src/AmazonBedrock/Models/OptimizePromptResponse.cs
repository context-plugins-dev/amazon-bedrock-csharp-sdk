using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OptimizePromptResponse
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("optimizedPrompt")]
    public required OptimizedPromptStream OptimizedPrompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
