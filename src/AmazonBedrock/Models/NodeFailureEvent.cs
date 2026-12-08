using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record NodeFailureEvent
{
    /// <summary>
    /// The name of the node where the failure occurred.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the node failure occurred.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The error code that identifies the type of failure that occurred at the node.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required ErrorCode ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A descriptive message that provides details about the node failure.
    /// </summary>
    [JsonPropertyName("errorMessage")]
    public required string ErrorMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
