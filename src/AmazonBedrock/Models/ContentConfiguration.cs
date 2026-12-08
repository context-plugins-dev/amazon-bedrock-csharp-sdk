using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ContentConfiguration
{
    /// <summary>
    /// Type of content to stream.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "MEMORY_RECORDS";

    /// <summary>
    /// Level of detail for streamed content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("level")]
    public LevelAmazonBedrockMemoriesApi? Level { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
