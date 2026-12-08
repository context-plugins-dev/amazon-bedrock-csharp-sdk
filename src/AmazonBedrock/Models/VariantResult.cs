using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record VariantResult
{
    /// <summary>
    /// The name of the treatment variant.
    /// </summary>
    [JsonPropertyName("variantName")]
    public required string VariantName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of sessions evaluated for this variant.
    /// </summary>
    [JsonPropertyName("sampleSize")]
    public required int SampleSize { get; init; }

    /// <summary>
    /// The mean evaluation score for this variant.
    /// </summary>
    [JsonPropertyName("mean")]
    public required double Mean { get; init; }

    /// <summary>
    /// The absolute change in mean score compared to the control variant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("absoluteChange")]
    public double? AbsoluteChange { get; init; }

    /// <summary>
    /// The percentage change in mean score compared to the control variant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("percentChange")]
    public double? PercentChange { get; init; }

    /// <summary>
    /// The p-value indicating the statistical significance of the observed difference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pValue")]
    public double? PValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidenceInterval")]
    public ConfidenceInterval? ConfidenceInterval { get; init; }

    /// <summary>
    /// Whether the observed difference is statistically significant.
    /// </summary>
    [JsonPropertyName("isSignificant")]
    public required bool IsSignificant { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
