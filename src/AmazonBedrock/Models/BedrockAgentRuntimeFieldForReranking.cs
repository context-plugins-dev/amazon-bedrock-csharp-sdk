using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeFieldForReranking
{
    /// <summary>
    /// The name of a metadata field to include in or exclude from consideration when reranking.
    /// </summary>
    [JsonPropertyName("fieldName")]
    public required string FieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
