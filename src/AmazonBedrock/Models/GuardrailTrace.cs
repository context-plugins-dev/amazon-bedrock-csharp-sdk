using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailTrace
{
    /// <summary>
    /// The trace action details used with the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public ActionGuardrailTrace? Action { get; init; }

    /// <summary>
    /// The details of the trace Id used in the Guardrail Trace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traceId")]
    public string? TraceId { get; init; }

    /// <summary>
    /// The details of the input assessments used in the Guardrail Trace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputAssessments")]
    public IReadOnlyList<BedrockAgentRuntimeGuardrailAssessment>? InputAssessments { get; init; }

    /// <summary>
    /// The details of the output assessments used in the Guardrail Trace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputAssessments")]
    public IReadOnlyList<BedrockAgentRuntimeGuardrailAssessment>? OutputAssessments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public Metadata? Metadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailTrace? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && TraceId.ValueEquals(other.TraceId)
            && InputAssessments.ValueEquals(other.InputAssessments)
            && OutputAssessments.ValueEquals(other.OutputAssessments)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(TraceId);
        hash.AddValue(InputAssessments);
        hash.AddValue(OutputAssessments);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
