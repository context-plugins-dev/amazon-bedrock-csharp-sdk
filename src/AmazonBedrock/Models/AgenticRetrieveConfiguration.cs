using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgenticRetrieveConfiguration
{
    /// <summary>
    /// The type of foundation model to use. CUSTOM uses a specified model, MANAGED uses the service default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foundationModelType")]
    public FoundationModelType? FoundationModelType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foundationModelConfiguration")]
    public FoundationModelConfiguration? FoundationModelConfiguration { get; init; }

    /// <summary>
    /// The type of reranking model to use. CUSTOM uses a specified model, MANAGED uses the service default. If not specified, defaults to MANAGED for managed embedding knowledge bases and NONE for custom embedding knowledge bases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rerankingModelType")]
    public RerankingModelTypeAmazonBedrockOperationsApi? RerankingModelType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rerankingConfiguration")]
    public AgenticRetrieveRerankingConfiguration? RerankingConfiguration { get; init; }

    /// <summary>
    /// The maximum number of agent iterations for retrieval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAgentIteration")]
    public int? MaxAgentIteration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
