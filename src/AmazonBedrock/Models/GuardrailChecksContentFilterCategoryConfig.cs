using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailChecksContentFilterCategoryConfig
{
    /// <summary>
    /// The content filter category to evaluate.
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryAmazonBedrockOperationsApi Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
