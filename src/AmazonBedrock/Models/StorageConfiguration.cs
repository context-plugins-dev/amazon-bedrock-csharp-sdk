using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record StorageConfiguration
{
    /// <summary>
    /// The vector store service in which the knowledge base is stored.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeStorageConfiguration Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opensearchServerlessConfiguration")]
    public OpenSearchServerlessConfiguration? OpensearchServerlessConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opensearchManagedClusterConfiguration")]
    public OpenSearchManagedClusterConfiguration? OpensearchManagedClusterConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pineconeConfiguration")]
    public PineconeConfiguration? PineconeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redisEnterpriseCloudConfiguration")]
    public RedisEnterpriseCloudConfiguration? RedisEnterpriseCloudConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rdsConfiguration")]
    public RdsConfiguration? RdsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mongoDbAtlasConfiguration")]
    public MongoDbAtlasConfiguration? MongoDbAtlasConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("neptuneAnalyticsConfiguration")]
    public NeptuneAnalyticsConfiguration? NeptuneAnalyticsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3VectorsConfiguration")]
    public S3VectorsConfiguration? S3VectorsConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
