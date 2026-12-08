using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SessionsInvocationStepsRequestListInvocationSteps
{
    /// <summary>
    /// The unique identifier (in UUID format) for the invocation to list invocation steps for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationIdentifier")]
    public string? InvocationIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
