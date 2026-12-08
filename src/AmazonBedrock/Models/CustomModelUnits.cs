using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CustomModelUnits
{
    /// <summary>
    /// The number of custom model units used to host a model copy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customModelUnitsPerModelCopy")]
    public int? CustomModelUnitsPerModelCopy { get; init; }

    /// <summary>
    /// The version of the custom model unit. Use to determine the billing rate for the custom model unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customModelUnitsVersion")]
    public string? CustomModelUnitsVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
