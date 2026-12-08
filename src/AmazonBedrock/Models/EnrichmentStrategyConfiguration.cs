using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EnrichmentStrategyConfiguration
{
    /// <summary>
    /// The method used for the context enrichment strategy.
    /// </summary>
    [JsonPropertyName("method")]
    public string Method { get; } = "CHUNK_ENTITY_EXTRACTION";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
