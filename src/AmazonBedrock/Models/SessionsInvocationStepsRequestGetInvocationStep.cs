using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SessionsInvocationStepsRequestGetInvocationStep
{
    /// <summary>
    /// The unique identifier for the invocation in UUID format.
    /// </summary>
    [JsonPropertyName("invocationIdentifier")]
    public required string InvocationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
