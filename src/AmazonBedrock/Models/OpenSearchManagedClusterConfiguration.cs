using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OpenSearchManagedClusterConfiguration
{
    /// <summary>
    /// The endpoint URL the OpenSearch domain.
    /// </summary>
    [JsonPropertyName("domainEndpoint")]
    public required string DomainEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the OpenSearch domain.
    /// </summary>
    [JsonPropertyName("domainArn")]
    public required string DomainArn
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
    public required OpenSearchManagedClusterFieldMapping FieldMapping
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
