using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record KnowledgeBaseConfiguration
{
    /// <summary>
    /// The type of data that the data source is converted into for the knowledge base. Choose MANAGED to create a managed knowledge base.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAmazonBedrockKnowledgeBasesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vectorKnowledgeBaseConfiguration")]
    public VectorKnowledgeBaseConfiguration? VectorKnowledgeBaseConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedKnowledgeBaseConfiguration")]
    public ManagedKnowledgeBaseConfiguration? ManagedKnowledgeBaseConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kendraKnowledgeBaseConfiguration")]
    public KendraKnowledgeBaseConfiguration? KendraKnowledgeBaseConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sqlKnowledgeBaseConfiguration")]
    public SqlKnowledgeBaseConfiguration? SqlKnowledgeBaseConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
