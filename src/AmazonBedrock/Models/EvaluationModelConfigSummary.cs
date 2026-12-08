using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationModelConfigSummary
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the models used for the evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockModelIdentifiers")]
    public IReadOnlyList<string>? BedrockModelIdentifiers { get; init; }

    /// <summary>
    /// A label that identifies the models used for a model evaluation job where you provide your own inference response data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("precomputedInferenceSourceIdentifiers")]
    public IReadOnlyList<string>? PrecomputedInferenceSourceIdentifiers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationModelConfigSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BedrockModelIdentifiers.ValueEquals(other.BedrockModelIdentifiers)
            && PrecomputedInferenceSourceIdentifiers.ValueEquals(other.PrecomputedInferenceSourceIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BedrockModelIdentifiers);
        hash.AddValue(PrecomputedInferenceSourceIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
