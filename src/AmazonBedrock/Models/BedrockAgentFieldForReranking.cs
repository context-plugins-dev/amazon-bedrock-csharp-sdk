using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentFieldForReranking
{
    /// <summary>
    /// The name of the metadata field to include or exclude during reranking.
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
