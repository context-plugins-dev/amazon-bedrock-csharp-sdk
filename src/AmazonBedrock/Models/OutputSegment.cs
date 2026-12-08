using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record OutputSegment
{
    /// <summary>
    /// Status of blueprint match
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOutputStatus")]
    public CustomOutputStatus? CustomOutputStatus { get; init; }

    /// <summary>
    /// Custom output response
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOutput")]
    public string? CustomOutput { get; init; }

    /// <summary>
    /// Standard output response
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standardOutput")]
    public string? StandardOutput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
