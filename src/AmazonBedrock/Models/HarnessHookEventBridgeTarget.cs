using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessHookEventBridgeTarget
{
    /// <summary>
    /// The ARN of the Amazon EventBridge event bus to send hook events to.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
