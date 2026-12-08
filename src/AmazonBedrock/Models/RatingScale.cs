using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record RatingScale
{
    /// <summary>
    /// The numerical rating scale with defined score values and descriptions for quantitative evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numerical")]
    public IReadOnlyList<NumericalScaleDefinition>? Numerical { get; init; }

    /// <summary>
    /// The categorical rating scale with named categories and definitions for qualitative evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categorical")]
    public IReadOnlyList<CategoricalScaleDefinition>? Categorical { get; init; }

    /// <summary>
    /// A list of dimensions that lets an LLM-as-a-judge evaluator score several dimensions of the same target in a single evaluation. Each dimension has its own instruction and rating scale, and produces its own result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiDimensional")]
    public IReadOnlyList<EvaluationDimension>? MultiDimensional { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RatingScale? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Numerical.ValueEquals(other.Numerical)
            && Categorical.ValueEquals(other.Categorical)
            && MultiDimensional.ValueEquals(other.MultiDimensional)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Numerical);
        hash.AddValue(Categorical);
        hash.AddValue(MultiDimensional);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
