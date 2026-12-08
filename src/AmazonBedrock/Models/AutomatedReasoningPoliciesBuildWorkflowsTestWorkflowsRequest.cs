using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPoliciesBuildWorkflowsTestWorkflowsRequest
{
    /// <summary>
    /// The list of test identifiers to run. If not provided, all tests for the policy are run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testCaseIds")]
    public IReadOnlyList<string>? TestCaseIds { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request but doesn't return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPoliciesBuildWorkflowsTestWorkflowsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TestCaseIds.ValueEquals(other.TestCaseIds)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TestCaseIds);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
