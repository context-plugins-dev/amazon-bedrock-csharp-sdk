using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedEvaluationCustomMetricConfig
{
    /// <summary>
    /// Defines a list of custom metrics to be used in an Amazon Bedrock evaluation job.
    /// </summary>
    [JsonPropertyName("customMetrics")]
    public required IReadOnlyList<AutomatedEvaluationCustomMetricSource> CustomMetrics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("evaluatorModelConfig")]
    public required CustomMetricEvaluatorModelConfig EvaluatorModelConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedEvaluationCustomMetricConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomMetrics.ValueEquals(other.CustomMetrics)
            && EvaluatorModelConfig.ValueEquals(other.EvaluatorModelConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomMetrics);
        hash.AddValue(EvaluatorModelConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
