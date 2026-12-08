using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OpenSearchServerlessConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the OpenSearch Service vector store.
    /// </summary>
    [JsonPropertyName("collectionArn")]
    public required string CollectionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the vector store.
    /// </summary>
    [JsonPropertyName("vectorIndexName")]
    public required string VectorIndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fieldMapping")]
    public required OpenSearchServerlessFieldMapping FieldMapping
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
