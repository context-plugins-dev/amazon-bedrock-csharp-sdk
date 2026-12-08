using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UnsatisfiedConnectionConditionsFlowValidationDetails
{
    /// <summary>
    /// The name of the connection with unsatisfied conditions.
    /// </summary>
    [JsonPropertyName("connection")]
    public required string Connection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
