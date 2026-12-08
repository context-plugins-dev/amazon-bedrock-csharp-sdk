using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MouseDragArguments
{
    /// <summary>
    /// The ending X coordinate for the drag.
    /// </summary>
    [JsonPropertyName("endX")]
    public required int EndX { get; init; }

    /// <summary>
    /// The ending Y coordinate for the drag.
    /// </summary>
    [JsonPropertyName("endY")]
    public required int EndY { get; init; }

    /// <summary>
    /// The starting X coordinate for the drag.
    /// </summary>
    [JsonPropertyName("startX")]
    public required int StartX { get; init; }

    /// <summary>
    /// The starting Y coordinate for the drag.
    /// </summary>
    [JsonPropertyName("startY")]
    public required int StartY { get; init; }

    /// <summary>
    /// The mouse button to use for the drag. Defaults to LEFT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("button")]
    public ButtonMouseDragArguments? Button { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
