using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdateAbTestResponse
{
    /// <summary>
    /// The unique identifier of the updated A/B test.
    /// </summary>
    [JsonPropertyName("abTestId")]
    public required string AbTestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the updated A/B test.
    /// </summary>
    [JsonPropertyName("abTestArn")]
    public required string AbTestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the A/B test.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantWxsnwb Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The execution status of the A/B test.
    /// </summary>
    [JsonPropertyName("executionStatus")]
    public required ExecutionStatus ExecutionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the A/B test was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
