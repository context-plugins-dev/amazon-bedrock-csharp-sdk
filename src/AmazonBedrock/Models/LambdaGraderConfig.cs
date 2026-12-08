using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LambdaGraderConfig
{
    /// <summary>
    /// ARN of the AWS Lambda function that will evaluate model responses and return reward scores for RFT training.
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
