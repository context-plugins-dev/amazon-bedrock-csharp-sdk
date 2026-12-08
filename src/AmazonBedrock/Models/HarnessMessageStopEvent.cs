using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record HarnessMessageStopEvent
{
    /// <summary>
    /// The reason the agent stopped generating.
    /// </summary>
    [JsonPropertyName("stopReason")]
    public required StopReasonAmazonBedrockHarnessesApi StopReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
