using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LambdaEvaluatorConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Lambda function that implements the evaluation logic.
    /// </summary>
    [JsonPropertyName("lambdaArn")]
    public required string LambdaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timeout in seconds for the Lambda function invocation. Defaults to 60. Must be between 1 and 300.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaTimeoutInSeconds")]
    public int? LambdaTimeoutInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
