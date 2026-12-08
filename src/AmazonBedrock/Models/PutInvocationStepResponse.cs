using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PutInvocationStepResponse
{
    /// <summary>
    /// The unique identifier of the invocation step in UUID format.
    /// </summary>
    [JsonPropertyName("invocationStepId")]
    public required string InvocationStepId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
