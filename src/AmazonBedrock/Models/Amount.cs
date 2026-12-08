using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Amount
{
    /// <summary>
    /// The numeric value of the amount.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The currency code for the amount.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; } = "USD";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
