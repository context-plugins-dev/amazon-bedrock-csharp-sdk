using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationsEvaluateRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("evaluationInput")]
    public required EvaluationInput EvaluationInput
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationTarget")]
    public EvaluationTarget? EvaluationTarget { get; init; }

    /// <summary>
    /// Ground truth data to compare against agent responses during evaluation. Allows to provide expected responses, assertions, and expected tool trajectories at different evaluation levels. Session-level reference inputs apply to the entire conversation, while trace-level reference inputs target specific request-response interactions identified by trace ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationReferenceInputs")]
    public IReadOnlyList<EvaluationReferenceInput>? EvaluationReferenceInputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationsEvaluateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluationInput.ValueEquals(other.EvaluationInput)
            && EvaluationTarget.ValueEquals(other.EvaluationTarget)
            && EvaluationReferenceInputs.ValueEquals(other.EvaluationReferenceInputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluationInput);
        hash.AddValue(EvaluationTarget);
        hash.AddValue(EvaluationReferenceInputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
