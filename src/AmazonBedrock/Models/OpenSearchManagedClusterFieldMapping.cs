using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OpenSearchManagedClusterFieldMapping
{
    /// <summary>
    /// The name of the field in which Amazon Bedrock stores the vector embeddings for your data sources.
    /// </summary>
    [JsonPropertyName("vectorField")]
    public required string VectorField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the field in which Amazon Bedrock stores the raw text from your data. The text is split according to the chunking strategy you choose.
    /// </summary>
    [JsonPropertyName("textField")]
    public required string TextField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the field in which Amazon Bedrock stores metadata about the vector store.
    /// </summary>
    [JsonPropertyName("metadataField")]
    public required string MetadataField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
