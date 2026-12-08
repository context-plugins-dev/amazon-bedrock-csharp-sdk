using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluatorSummary
{
    /// <summary>
    /// The unique identifier of the evaluator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluatorId")]
    public string? EvaluatorId { get; init; }

    /// <summary>
    /// The name of the dimension that this summary covers. This field is set only for evaluators that use a multi-dimensional rating scale, where each dimension is summarized separately. For single-scale evaluators, this field is not set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationDimensionName")]
    public string? EvaluationDimensionName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statistics")]
    public EvaluatorStatistics? Statistics { get; init; }

    /// <summary>
    /// The total number of sessions evaluated by this evaluator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalEvaluated")]
    public int? TotalEvaluated { get; init; }

    /// <summary>
    /// The total number of sessions that failed evaluation by this evaluator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalFailed")]
    public int? TotalFailed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
