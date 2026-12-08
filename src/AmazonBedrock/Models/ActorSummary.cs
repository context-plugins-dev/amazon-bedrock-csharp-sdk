using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ActorSummary
{
    /// <summary>
    /// The unique identifier of the actor.
    /// </summary>
    [JsonPropertyName("actorId")]
    public required string ActorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
