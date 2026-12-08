using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvocationStepSummary
{
    /// <summary>
    /// The unique identifier for the session associated with the invocation step.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the invocation in UUID format.
    /// </summary>
    [JsonPropertyName("invocationId")]
    public required string InvocationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier (in UUID format) for the invocation step.
    /// </summary>
    [JsonPropertyName("invocationStepId")]
    public required string InvocationStepId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the invocation step was created.
    /// </summary>
    [JsonPropertyName("invocationStepTime")]
    public required DateTimeOffset InvocationStepTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
