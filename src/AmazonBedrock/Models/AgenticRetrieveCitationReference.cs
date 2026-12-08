using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveCitationReference
{
    /// <summary>
    /// Index into the results array on the same event.
    /// </summary>
    [JsonPropertyName("resultIndex")]
    public required int ResultIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
