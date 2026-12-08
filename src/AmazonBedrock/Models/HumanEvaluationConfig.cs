using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HumanEvaluationConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("humanWorkflowConfig")]
    public HumanWorkflowConfig? HumanWorkflowConfig { get; init; }

    /// <summary>
    /// A HumanEvaluationCustomMetric object. It contains the names the metrics, how the metrics are to be evaluated, an optional description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customMetrics")]
    public IReadOnlyList<HumanEvaluationCustomMetric>? CustomMetrics { get; init; }

    /// <summary>
    /// Use to specify the metrics, task, and prompt dataset to be used in your model evaluation job.
    /// </summary>
    [JsonPropertyName("datasetMetricConfigs")]
    public required IReadOnlyList<EvaluationDatasetMetricConfig> DatasetMetricConfigs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HumanEvaluationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HumanWorkflowConfig.ValueEquals(other.HumanWorkflowConfig)
            && CustomMetrics.ValueEquals(other.CustomMetrics)
            && DatasetMetricConfigs.ValueEquals(other.DatasetMetricConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HumanWorkflowConfig);
        hash.AddValue(CustomMetrics);
        hash.AddValue(DatasetMetricConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
