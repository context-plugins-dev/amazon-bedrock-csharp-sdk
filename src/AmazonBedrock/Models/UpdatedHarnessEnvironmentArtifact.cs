using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UpdatedHarnessEnvironmentArtifact
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optionalValue")]
    public HarnessEnvironmentArtifact? OptionalValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
