using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MongoDbAtlasConfiguration
{
    /// <summary>
    /// The endpoint URL of your MongoDB Atlas cluster for your knowledge base.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database name in your MongoDB Atlas cluster for your knowledge base.
    /// </summary>
    [JsonPropertyName("databaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The collection name of the knowledge base in MongoDB Atlas.
    /// </summary>
    [JsonPropertyName("collectionName")]
    public required string CollectionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the MongoDB Atlas vector search index.
    /// </summary>
    [JsonPropertyName("vectorIndexName")]
    public required string VectorIndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the secret that you created in Secrets Manager that contains user credentials for your MongoDB Atlas cluster.
    /// </summary>
    [JsonPropertyName("credentialsSecretArn")]
    public required string CredentialsSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fieldMapping")]
    public required MongoDbAtlasFieldMapping FieldMapping
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the VPC endpoint service in your account that is connected to your MongoDB Atlas cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpointServiceName")]
    public string? EndpointServiceName { get; init; }

    /// <summary>
    /// The name of the text search index in the MongoDB collection. This is required for using the hybrid search feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textIndexName")]
    public string? TextIndexName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
