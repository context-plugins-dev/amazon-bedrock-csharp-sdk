using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ApplyGuardrailResponse
{
    [JsonPropertyName("usage")]
    public required GuardrailUsage Usage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The action taken in the response from the guardrail.
    /// </summary>
    [JsonPropertyName("action")]
    public required ActionApplyGuardrailResponse Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the action taken when harmful content is detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionReason")]
    public string? ActionReason { get; init; }

    /// <summary>
    /// The output details in the response from the guardrail.
    /// </summary>
    [JsonPropertyName("outputs")]
    public required IReadOnlyList<GuardrailOutputContent> Outputs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The assessment details in the response from the guardrail.
    /// </summary>
    [JsonPropertyName("assessments")]
    public required IReadOnlyList<GuardrailAssessment> Assessments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailCoverage")]
    public GuardrailCoverage? GuardrailCoverage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplyGuardrailResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Usage.ValueEquals(other.Usage)
            && Action.ValueEquals(other.Action)
            && ActionReason.ValueEquals(other.ActionReason)
            && Outputs.ValueEquals(other.Outputs)
            && Assessments.ValueEquals(other.Assessments)
            && GuardrailCoverage.ValueEquals(other.GuardrailCoverage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Usage);
        hash.AddValue(Action);
        hash.AddValue(ActionReason);
        hash.AddValue(Outputs);
        hash.AddValue(Assessments);
        hash.AddValue(GuardrailCoverage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
