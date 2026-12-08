using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvocationStep
{
    /// <summary>
    /// The unique identifier of the session containing the invocation step.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier (in UUID format) for the invocation that includes the invocation step.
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

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("payload")]
    public required InvocationStepPayload Payload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
