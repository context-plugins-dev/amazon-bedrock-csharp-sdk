using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessSummarizationConfiguration
{
    /// <summary>
    /// The ratio of content to summarize.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summaryRatio")]
    public double? SummaryRatio { get; init; }

    /// <summary>
    /// The number of recent messages to preserve without summarization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preserveRecentMessages")]
    public int? PreserveRecentMessages { get; init; }

    /// <summary>
    /// The system prompt used for generating summaries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summarizationSystemPrompt")]
    public string? SummarizationSystemPrompt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
