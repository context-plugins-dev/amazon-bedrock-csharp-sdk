using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record EventMetadataFilterExpression
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("left")]
    public required LeftExpression Left
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Operator applied to the event metadata filter expression.
    /// </summary>
    [JsonPropertyName("operator")]
    public required OperatorAmazonBedrockSessionsApi Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("right")]
    public RightExpression? Right { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
