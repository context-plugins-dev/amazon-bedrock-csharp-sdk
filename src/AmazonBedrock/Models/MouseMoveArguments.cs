using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MouseMoveArguments
{
    /// <summary>
    /// The target X coordinate on screen.
    /// </summary>
    [JsonPropertyName("x")]
    public required int X { get; init; }

    /// <summary>
    /// The target Y coordinate on screen.
    /// </summary>
    [JsonPropertyName("y")]
    public required int Y { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
