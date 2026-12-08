using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SessionsInvocationsRequest
{
    /// <summary>
    /// A unique identifier for the invocation in UUID format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationId")]
    public string? InvocationId { get; init; }

    /// <summary>
    /// A description for the interactions in the invocation. For example, "User asking about weather in Seattle".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
