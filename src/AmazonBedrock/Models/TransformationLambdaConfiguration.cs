using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record TransformationLambdaConfiguration
{
    /// <summary>
    /// The function's ARN identifier.
    /// </summary>
    [JsonPropertyName("lambdaArn")]
    public required string LambdaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
