using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record TransformationConfiguration
{
    /// <summary>
    /// The mode of the transformation.
    /// </summary>
    [JsonPropertyName("mode")]
    public string Mode { get; } = "TEXT_TO_SQL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textToSqlConfiguration")]
    public TextToSqlConfiguration? TextToSqlConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
