using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ControlStats
{
    /// <summary>
    /// The name of the control variant.
    /// </summary>
    [JsonPropertyName("variantName")]
    public required string VariantName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of sessions evaluated for the control variant.
    /// </summary>
    [JsonPropertyName("sampleSize")]
    public required int SampleSize { get; init; }

    /// <summary>
    /// The mean evaluation score for the control variant.
    /// </summary>
    [JsonPropertyName("mean")]
    public required double Mean { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
