using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyGeneratedTestCase
{
    /// <summary>
    /// The input query or prompt that generated the content. This provides context for the validation.
    /// </summary>
    [JsonPropertyName("queryContent")]
    public required string QueryContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output content that's validated by the Automated Reasoning policy. This represents the foundation model response that will be checked for accuracy.
    /// </summary>
    [JsonPropertyName("guardContent")]
    public required string GuardContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected results of the generated test case. Possible values include: VALID - The claims are true. The claims are implied by the premises and the Automated Reasoning policy. Given the Automated Reasoning policy and premises, it is not possible for these claims to be false. In other words, there are no alternative answers that are true that contradict the claims. INVALID - The claims are false. The claims are not implied by the premises and Automated Reasoning policy. Furthermore, there exists different claims that are consistent with the premises and Automated Reasoning policy. SATISFIABLE
    /// </summary>
    [JsonPropertyName("expectedAggregatedFindingsResult")]
    public required ExpectedAggregatedFindingsResult ExpectedAggregatedFindingsResult
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
