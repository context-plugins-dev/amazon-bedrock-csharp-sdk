using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MouseScrollArguments
{
    /// <summary>
    /// The X coordinate on screen where the scroll occurs.
    /// </summary>
    [JsonPropertyName("x")]
    public required int X { get; init; }

    /// <summary>
    /// The Y coordinate on screen where the scroll occurs.
    /// </summary>
    [JsonPropertyName("y")]
    public required int Y { get; init; }

    /// <summary>
    /// The horizontal scroll delta. Valid range: -1000 to 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deltaX")]
    public int? DeltaX { get; init; }

    /// <summary>
    /// The vertical scroll delta. Valid range: -1000 to 1000. Negative values scroll down.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deltaY")]
    public int? DeltaY { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
