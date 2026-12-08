using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Variant
{
    /// <summary>
    /// The name of the variant. Must be C for control or T1 for treatment.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The percentage of traffic to route to this variant. Weights across all variants must sum to 100.
    /// </summary>
    [JsonPropertyName("weight")]
    public required int Weight { get; init; }

    [JsonPropertyName("variantConfiguration")]
    public required VariantConfiguration VariantConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
