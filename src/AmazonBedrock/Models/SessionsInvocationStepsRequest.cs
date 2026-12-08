using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SessionsInvocationStepsRequest
{
    /// <summary>
    /// The unique identifier (in UUID format) of the invocation to add the invocation step to.
    /// </summary>
    [JsonPropertyName("invocationIdentifier")]
    public required string InvocationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the invocation step occurred.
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

    /// <summary>
    /// The unique identifier of the invocation step in UUID format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationStepId")]
    public string? InvocationStepId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
