using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LambdaFunctionFlowNodeConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Lambda function to invoke.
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
