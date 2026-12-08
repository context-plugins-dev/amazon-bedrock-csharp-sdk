using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedEvaluationConfig
{
    /// <summary>
    /// Configuration details of the prompt datasets and metrics you want to use for your evaluation job.
    /// </summary>
    [JsonPropertyName("datasetMetricConfigs")]
    public required IReadOnlyList<EvaluationDatasetMetricConfig> DatasetMetricConfigs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluatorModelConfig")]
    public EvaluatorModelConfig? EvaluatorModelConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customMetricConfig")]
    public AutomatedEvaluationCustomMetricConfig? CustomMetricConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedEvaluationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetMetricConfigs.ValueEquals(other.DatasetMetricConfigs)
            && EvaluatorModelConfig.ValueEquals(other.EvaluatorModelConfig)
            && CustomMetricConfig.ValueEquals(other.CustomMetricConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetMetricConfigs);
        hash.AddValue(EvaluatorModelConfig);
        hash.AddValue(CustomMetricConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
