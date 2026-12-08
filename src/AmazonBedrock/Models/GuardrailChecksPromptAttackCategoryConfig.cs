using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailChecksPromptAttackCategoryConfig
{
    /// <summary>
    /// The prompt attack category to evaluate.
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryGuardrailChecksPromptAttackCategoryConfig Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
