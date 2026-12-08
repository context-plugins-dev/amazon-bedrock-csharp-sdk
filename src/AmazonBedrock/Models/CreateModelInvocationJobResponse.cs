using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CreateModelInvocationJobResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the batch inference job.
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
