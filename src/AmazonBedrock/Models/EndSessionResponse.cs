using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record EndSessionResponse
{
    /// <summary>
    /// The unique identifier of the session you ended.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the session you ended.
    /// </summary>
    [JsonPropertyName("sessionArn")]
    public required string SessionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the session you ended.
    /// </summary>
    [JsonPropertyName("sessionStatus")]
    public required SessionStatusEndSessionResponse SessionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
