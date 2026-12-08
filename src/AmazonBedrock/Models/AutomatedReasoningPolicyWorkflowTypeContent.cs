using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AutomatedReasoningPolicyWorkflowTypeContent
{
    /// <summary>
    /// The list of documents to be processed in a document ingestion workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documents")]
    public IReadOnlyList<AutomatedReasoningPolicyBuildWorkflowDocument>? Documents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyRepairAssets")]
    public AutomatedReasoningPolicyBuildWorkflowRepairContent? PolicyRepairAssets { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generateFidelityReportContent")]
    public AutomatedReasoningPolicyGenerateFidelityReportContent? GenerateFidelityReportContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iterativeRefinementContent")]
    public AutomatedReasoningPolicyIterativeRefinementContent? IterativeRefinementContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyWorkflowTypeContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Documents.ValueEquals(other.Documents)
            && PolicyRepairAssets.ValueEquals(other.PolicyRepairAssets)
            && GenerateFidelityReportContent.ValueEquals(other.GenerateFidelityReportContent)
            && IterativeRefinementContent.ValueEquals(other.IterativeRefinementContent)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Documents);
        hash.AddValue(PolicyRepairAssets);
        hash.AddValue(GenerateFidelityReportContent);
        hash.AddValue(IterativeRefinementContent);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
