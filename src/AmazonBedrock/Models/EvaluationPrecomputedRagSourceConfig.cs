using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record EvaluationPrecomputedRagSourceConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrieveSourceConfig")]
    public EvaluationPrecomputedRetrieveSourceConfig? RetrieveSourceConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrieveAndGenerateSourceConfig")]
    public EvaluationPrecomputedRetrieveAndGenerateSourceConfig? RetrieveAndGenerateSourceConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
