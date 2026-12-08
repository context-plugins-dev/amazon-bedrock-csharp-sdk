using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyTestResult
{
    [JsonPropertyName("testCase")]
    public required AutomatedReasoningPolicyTestCase TestCase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy that was tested.
    /// </summary>
    [JsonPropertyName("policyArn")]
    public required string PolicyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The overall status of the test run (e.g., COMPLETED, FAILED, IN_PROGRESS).
    /// </summary>
    [JsonPropertyName("testRunStatus")]
    public required TestRunStatus TestRunStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Detailed findings from the test run, including any issues, violations, or unexpected behaviors discovered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testFindings")]
    public IReadOnlyList<AutomatedReasoningCheckFinding>? TestFindings { get; init; }

    /// <summary>
    /// The overall result of the test run, indicating whether the policy passed or failed validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testRunResult")]
    public TestRunResult? TestRunResult { get; init; }

    /// <summary>
    /// A summary of all test findings, aggregated to provide an overall assessment of policy quality and correctness.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregatedTestFindingsResult")]
    public AggregatedTestFindingsResult? AggregatedTestFindingsResult { get; init; }

    /// <summary>
    /// The timestamp when the test results were last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyTestResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TestCase.ValueEquals(other.TestCase)
            && PolicyArn.ValueEquals(other.PolicyArn)
            && TestRunStatus.ValueEquals(other.TestRunStatus)
            && TestFindings.ValueEquals(other.TestFindings)
            && TestRunResult.ValueEquals(other.TestRunResult)
            && AggregatedTestFindingsResult.ValueEquals(other.AggregatedTestFindingsResult)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TestCase);
        hash.AddValue(PolicyArn);
        hash.AddValue(TestRunStatus);
        hash.AddValue(TestFindings);
        hash.AddValue(TestRunResult);
        hash.AddValue(AggregatedTestFindingsResult);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
