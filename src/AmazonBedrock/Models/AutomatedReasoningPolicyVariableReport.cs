using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyVariableReport
{
    /// <summary>
    /// The name of the policy variable being analyzed in this report.
    /// </summary>
    [JsonPropertyName("policyVariable")]
    public required string PolicyVariable
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// References to statements from the source documents that provide the basis or justification for this variable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groundingStatements")]
    public IReadOnlyList<AutomatedReasoningPolicyStatementReference>? GroundingStatements { get; init; }

    /// <summary>
    /// Explanations describing how the source statements support and justify this specific variable definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groundingJustifications")]
    public IReadOnlyList<string>? GroundingJustifications { get; init; }

    /// <summary>
    /// A score from 0.0 to 1.0 indicating how accurately this variable represents concepts from the source material.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accuracyScore")]
    public double? AccuracyScore { get; init; }

    /// <summary>
    /// A textual explanation of the accuracy score, describing why the variable received this particular accuracy rating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accuracyJustification")]
    public string? AccuracyJustification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyVariableReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyVariable.ValueEquals(other.PolicyVariable)
            && GroundingStatements.ValueEquals(other.GroundingStatements)
            && GroundingJustifications.ValueEquals(other.GroundingJustifications)
            && AccuracyScore.ValueEquals(other.AccuracyScore)
            && AccuracyJustification.ValueEquals(other.AccuracyJustification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyVariable);
        hash.AddValue(GroundingStatements);
        hash.AddValue(GroundingJustifications);
        hash.AddValue(AccuracyScore);
        hash.AddValue(AccuracyJustification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
