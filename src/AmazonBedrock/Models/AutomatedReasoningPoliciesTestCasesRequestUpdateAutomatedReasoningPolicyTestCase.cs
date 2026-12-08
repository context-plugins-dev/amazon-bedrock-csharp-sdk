using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPoliciesTestCasesRequestUpdateAutomatedReasoningPolicyTestCase
{
    /// <summary>
    /// The updated content to be validated by the Automated Reasoning policy.
    /// </summary>
    [JsonPropertyName("guardContent")]
    public required string GuardContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated input query or prompt that generated the content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryContent")]
    public string? QueryContent { get; init; }

    /// <summary>
    /// The timestamp when the test was last updated. This is used as a concurrency token to prevent conflicting modifications.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    /// <summary>
    /// The updated expected result of the Automated Reasoning check.
    /// </summary>
    [JsonPropertyName("expectedAggregatedFindingsResult")]
    public required ExpectedAggregatedFindingsResultAutomatedReasoningPoliciesTestCasesRequestVariantVxtkcw ExpectedAggregatedFindingsResult
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated minimum confidence level for logic validation. If null is provided, the threshold will be removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidenceThreshold")]
    public double? ConfidenceThreshold { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
