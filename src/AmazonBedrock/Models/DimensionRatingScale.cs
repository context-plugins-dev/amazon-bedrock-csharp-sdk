using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record DimensionRatingScale
{
    /// <summary>
    /// The numerical rating scale with defined score values and descriptions for quantitative evaluation of the dimension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numerical")]
    public IReadOnlyList<NumericalScaleDefinition>? Numerical { get; init; }

    /// <summary>
    /// The categorical rating scale with named categories and definitions for qualitative evaluation of the dimension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categorical")]
    public IReadOnlyList<CategoricalScaleDefinition>? Categorical { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DimensionRatingScale? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Numerical.ValueEquals(other.Numerical)
            && Categorical.ValueEquals(other.Categorical)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Numerical);
        hash.AddValue(Categorical);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
