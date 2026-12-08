using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailChecksPromptAttackResultEntry
{
    /// <summary>
    /// The prompt attack category that was evaluated.
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryGuardrailChecksPromptAttackResultEntry Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The severity score for the category, ranging from 0.0 to 1.0. Higher values indicate greater severity.
    /// </summary>
    [JsonPropertyName("severityScore")]
    public required double SeverityScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
