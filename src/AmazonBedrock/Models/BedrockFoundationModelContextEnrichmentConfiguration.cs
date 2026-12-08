using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockFoundationModelContextEnrichmentConfiguration
{
    [JsonPropertyName("enrichmentStrategyConfiguration")]
    public required EnrichmentStrategyConfiguration EnrichmentStrategyConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the model used to create vector embeddings for the knowledge base.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
