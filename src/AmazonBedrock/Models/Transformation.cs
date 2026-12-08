using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Transformation
{
    [JsonPropertyName("transformationFunction")]
    public required TransformationFunction TransformationFunction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the service applies the transformation.
    /// </summary>
    [JsonPropertyName("stepToApply")]
    public string StepToApply { get; } = "POST_CHUNKING";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
