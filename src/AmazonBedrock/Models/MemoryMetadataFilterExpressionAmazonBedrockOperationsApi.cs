using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MemoryMetadataFilterExpressionAmazonBedrockOperationsApi
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("left")]
    public required MemoryRecordLeftExpression Left
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relationship between the metadata key and value to match when applying the metadata filter.
    /// </summary>
    [JsonPropertyName("operator")]
    public required OperatorMemoryMetadataFilterExpression Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("right")]
    public MemoryRecordRightExpression? Right { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
