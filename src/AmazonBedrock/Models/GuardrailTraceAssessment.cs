using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailTraceAssessment
{
    /// <summary>
    /// The output from the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelOutput")]
    public IReadOnlyList<string>? ModelOutput { get; init; }

    /// <summary>
    /// The input assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputAssessment")]
    public IReadOnlyDictionary<string, GuardrailAssessment>? InputAssessment
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// the output assessments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputAssessments")]
    public IReadOnlyDictionary<string, JsonElement>? OutputAssessments
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Provides the reason for the action taken when harmful content is detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionReason")]
    public string? ActionReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailTraceAssessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelOutput.ValueEquals(other.ModelOutput)
            && InputAssessment.ValueEquals(other.InputAssessment)
            && OutputAssessments.ValueEquals(other.OutputAssessments)
            && ActionReason.ValueEquals(other.ActionReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelOutput);
        hash.AddValue(InputAssessment);
        hash.AddValue(OutputAssessments);
        hash.AddValue(ActionReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
