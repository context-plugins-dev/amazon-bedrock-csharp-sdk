using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CustomMetricEvaluatorModelConfig
{
    /// <summary>
    /// Defines the model you want to evaluate custom metrics in an Amazon Bedrock evaluation job.
    /// </summary>
    [JsonPropertyName("bedrockEvaluatorModels")]
    public required IReadOnlyList<CustomMetricBedrockEvaluatorModel> BedrockEvaluatorModels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomMetricEvaluatorModelConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BedrockEvaluatorModels.ValueEquals(other.BedrockEvaluatorModels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BedrockEvaluatorModels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
