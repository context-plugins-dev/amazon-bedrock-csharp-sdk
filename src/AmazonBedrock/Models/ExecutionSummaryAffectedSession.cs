using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ExecutionSummaryAffectedSession
{
    /// <summary>
    /// The unique identifier of the session.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The approach taken by the agent during this session.
    /// </summary>
    [JsonPropertyName("approachTaken")]
    public required string ApproachTaken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The final outcome of the session.
    /// </summary>
    [JsonPropertyName("finalOutcome")]
    public required string FinalOutcome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
