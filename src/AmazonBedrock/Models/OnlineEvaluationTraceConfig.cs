using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OnlineEvaluationTraceConfig
{
    /// <summary>
    /// The ARN of the online evaluation configuration to reuse sessions from.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigArn")]
    public required string OnlineEvaluationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start time of the time range. Only sessions evaluated at or after this timestamp are included.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end time of the time range. Only sessions evaluated before this timestamp are included.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required string EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
