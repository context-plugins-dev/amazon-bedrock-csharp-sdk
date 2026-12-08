using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ManagedKnowledgeBaseConfiguration
{
    /// <summary>
    /// Choose CUSTOM to provide your own Bedrock embedding model ARN. Choose MANAGED to use a service-managed embedding model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddingModelType")]
    public EmbeddingModelType? EmbeddingModelType { get; init; }

    /// <summary>
    /// The ARN for the embeddings model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddingModelArn")]
    public string? EmbeddingModelArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddingModelConfiguration")]
    public EmbeddingModelConfiguration? EmbeddingModelConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverSideEncryptionConfiguration")]
    public ServerSideEncryptionConfiguration? ServerSideEncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supplementalDataStorageConfiguration")]
    public SupplementalDataStorageConfiguration? SupplementalDataStorageConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
