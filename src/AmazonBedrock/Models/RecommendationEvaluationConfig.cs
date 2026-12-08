using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RecommendationEvaluationConfig
{
    /// <summary>
    /// The list of evaluators to use for assessing recommendation quality.
    /// </summary>
    [JsonPropertyName("evaluators")]
    public required IReadOnlyList<RecommendationEvaluatorReference> Evaluators
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecommendationEvaluationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Evaluators.ValueEquals(other.Evaluators)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Evaluators);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
