using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KnowledgeBaseRetrievalConfiguration
{
    [JsonPropertyName("vectorSearchConfiguration")]
    public required KnowledgeBaseVectorSearchConfiguration VectorSearchConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
