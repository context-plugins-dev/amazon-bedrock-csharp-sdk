using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CrawlFilterConfiguration
{
    /// <summary>
    /// The type of filtering that you want to apply to certain objects or content of the data source. For example, the PATTERN type is regular expression patterns you can apply to filter your content.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "PATTERN";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("patternObjectFilter")]
    public PatternObjectFilterConfiguration? PatternObjectFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
