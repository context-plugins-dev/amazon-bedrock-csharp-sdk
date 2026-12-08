using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyTestCase
{
    /// <summary>
    /// The unique identifier of the test.
    /// </summary>
    [JsonPropertyName("testCaseId")]
    public required string TestCaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output content to be validated by the policy, typically representing a foundation model response.
    /// </summary>
    [JsonPropertyName("guardContent")]
    public required string GuardContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The input query or prompt that generated the content. This provides context for the validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryContent")]
    public string? QueryContent { get; init; }

    /// <summary>
    /// The expected result of the Automated Reasoning check for this test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedAggregatedFindingsResult")]
    public ExpectedAggregatedFindingsResultAutomatedReasoningPolicyTestCase? ExpectedAggregatedFindingsResult { get; init; }

    /// <summary>
    /// The timestamp when the test was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the test was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The minimum confidence level for logic validation. Content meeting this threshold is considered high-confidence and can be validated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidenceThreshold")]
    public double? ConfidenceThreshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
