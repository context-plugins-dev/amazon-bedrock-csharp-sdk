using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SupplementalDataStorageLocation
{
    /// <summary>
    /// Specifies the storage service used for this location.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "S3";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Location")]
    public BedrockAgentS3Location? S3Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
