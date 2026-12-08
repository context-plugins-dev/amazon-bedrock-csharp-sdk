using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationDimension
{
    /// <summary>
    /// The name of the dimension. This name is unique within the evaluator and identifies the dimension's results.
    /// </summary>
    [JsonPropertyName("dimensionName")]
    public required string DimensionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instruction to the evaluator model for this dimension, describing what the model should judge when scoring the dimension.
    /// </summary>
    [JsonPropertyName("dimensionInstruction")]
    public required string DimensionInstruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("dimensionRatingScale")]
    public required DimensionRatingScale DimensionRatingScale
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
