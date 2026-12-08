using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BlueprintsRequestGetBlueprint
{
    /// <summary>
    /// Optional field to get a specific Blueprint version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintVersion")]
    public string? BlueprintVersion { get; init; }

    /// <summary>
    /// Optional field to get a specific Blueprint stage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintStage")]
    public BlueprintStageBlueprintsRequest? BlueprintStage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
