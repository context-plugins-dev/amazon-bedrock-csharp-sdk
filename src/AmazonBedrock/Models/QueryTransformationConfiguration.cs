using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record QueryTransformationConfiguration
{
    /// <summary>
    /// The type of transformation to apply to the prompt.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "QUERY_DECOMPOSITION";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
