using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgenticRetrieveMemoryMetadataFilter
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("left")]
    public required AgenticRetrieveMemoryMetadataFilterLeft Left
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relationship that the metadata key and value must have for a memory record to match.
    /// </summary>
    [JsonPropertyName("operator")]
    public required OperatorAmazonBedrockOperationsApi Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("right")]
    public AgenticRetrieveMemoryMetadataFilterRight? Right { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
