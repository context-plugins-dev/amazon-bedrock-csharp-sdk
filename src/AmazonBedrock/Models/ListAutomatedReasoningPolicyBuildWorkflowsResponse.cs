using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ListAutomatedReasoningPolicyBuildWorkflowsResponse
{
    /// <summary>
    /// A list of build workflow summaries, each containing key information about a build workflow including its status and timestamps.
    /// </summary>
    [JsonPropertyName("automatedReasoningPolicyBuildWorkflowSummaries")]
    public required IReadOnlyList<AutomatedReasoningPolicyBuildWorkflowSummary> AutomatedReasoningPolicyBuildWorkflowSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A pagination token to use in subsequent requests to retrieve additional build workflows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAutomatedReasoningPolicyBuildWorkflowsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutomatedReasoningPolicyBuildWorkflowSummaries.ValueEquals(
                other.AutomatedReasoningPolicyBuildWorkflowSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutomatedReasoningPolicyBuildWorkflowSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
