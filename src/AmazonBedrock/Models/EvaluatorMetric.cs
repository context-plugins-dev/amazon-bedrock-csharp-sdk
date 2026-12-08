using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluatorMetric
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the evaluator.
    /// </summary>
    [JsonPropertyName("evaluatorArn")]
    public required string EvaluatorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("controlStats")]
    public required ControlStats ControlStats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The results for each treatment variant compared against the control.
    /// </summary>
    [JsonPropertyName("variantResults")]
    public required IReadOnlyList<VariantResult> VariantResults
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluatorMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluatorArn.ValueEquals(other.EvaluatorArn)
            && ControlStats.ValueEquals(other.ControlStats)
            && VariantResults.ValueEquals(other.VariantResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluatorArn);
        hash.AddValue(ControlStats);
        hash.AddValue(VariantResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
