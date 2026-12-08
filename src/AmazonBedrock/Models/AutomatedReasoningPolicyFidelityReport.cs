using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyFidelityReport
{
    /// <summary>
    /// A score from 0.0 to 1.0 indicating how well the policy covers the statements in the source documents. A higher score means more of the source content is represented in the policy.
    /// </summary>
    [JsonPropertyName("coverageScore")]
    public required double CoverageScore { get; init; }

    /// <summary>
    /// A score from 0.0 to 1.0 indicating how accurate the policy rules are relative to the source documents. A higher score means the policy rules more faithfully represent the source material.
    /// </summary>
    [JsonPropertyName("accuracyScore")]
    public required double AccuracyScore { get; init; }

    /// <summary>
    /// A mapping from rule identifiers to detailed fidelity reports for each rule, showing which source statements ground each rule and how accurate it is.
    /// </summary>
    [JsonPropertyName("ruleReports")]
    public required IReadOnlyDictionary<string, AutomatedReasoningPolicyRuleReport> RuleReports
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// A mapping from variable names to detailed fidelity reports for each variable, showing which source statements ground each variable and how accurate it is.
    /// </summary>
    [JsonPropertyName("variableReports")]
    public required IReadOnlyDictionary<string, AutomatedReasoningPolicyVariableReport> VariableReports
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of source documents with their content broken down into atomic statements and annotated with line numbers for precise referencing.
    /// </summary>
    [JsonPropertyName("documentSources")]
    public required IReadOnlyList<AutomatedReasoningPolicyReportSourceDocument> DocumentSources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyFidelityReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoverageScore.ValueEquals(other.CoverageScore)
            && AccuracyScore.ValueEquals(other.AccuracyScore)
            && RuleReports.ValueEquals(other.RuleReports)
            && VariableReports.ValueEquals(other.VariableReports)
            && DocumentSources.ValueEquals(other.DocumentSources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoverageScore);
        hash.AddValue(AccuracyScore);
        hash.AddValue(RuleReports);
        hash.AddValue(VariableReports);
        hash.AddValue(DocumentSources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
