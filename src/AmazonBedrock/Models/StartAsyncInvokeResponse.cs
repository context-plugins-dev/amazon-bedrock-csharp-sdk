using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record StartAsyncInvokeResponse
{
    /// <summary>
    /// The ARN of the invocation.
    /// </summary>
    [JsonPropertyName("invocationArn")]
    public required string InvocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
