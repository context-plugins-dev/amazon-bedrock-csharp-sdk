using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AbTestResults
{
    /// <summary>
    /// The timestamp when the analysis was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisTimestamp")]
    public string? AnalysisTimestamp { get; init; }

    /// <summary>
    /// The per-evaluator metrics comparing control and treatment variants.
    /// </summary>
    [JsonPropertyName("evaluatorMetrics")]
    public required IReadOnlyList<EvaluatorMetric> EvaluatorMetrics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AbTestResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalysisTimestamp.ValueEquals(other.AnalysisTimestamp)
            && EvaluatorMetrics.ValueEquals(other.EvaluatorMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalysisTimestamp);
        hash.AddValue(EvaluatorMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
