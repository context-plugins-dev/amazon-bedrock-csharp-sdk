using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record VectorKnowledgeBaseConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the model used to create vector embeddings for the knowledge base.
    /// </summary>
    [JsonPropertyName("embeddingModelArn")]
    public required string EmbeddingModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddingModelConfiguration")]
    public EmbeddingModelConfiguration? EmbeddingModelConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supplementalDataStorageConfiguration")]
    public SupplementalDataStorageConfiguration? SupplementalDataStorageConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
