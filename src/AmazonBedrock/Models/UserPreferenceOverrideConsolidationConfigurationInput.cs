using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UserPreferenceOverrideConsolidationConfigurationInput
{
    /// <summary>
    /// The text to append to the prompt for user preference consolidation.
    /// </summary>
    [JsonPropertyName("appendToPrompt")]
    public required string AppendToPrompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model ID to use for user preference consolidation.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
