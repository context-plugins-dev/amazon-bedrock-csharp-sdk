using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LlmExtractionConfig
{
    /// <summary>
    /// Instructions for extraction. Supports built-in operators like LATEST_VALUE or custom natural-language instructions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("llmExtractionInstruction")]
    public string? LlmExtractionInstruction { get; init; }

    /// <summary>
    /// Description of what this metadata field represents.
    /// </summary>
    [JsonPropertyName("definition")]
    public required string Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validation")]
    public ValidationModel? Validation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
