using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyBuildStepMessage
{
    /// <summary>
    /// The content of the message, describing what occurred during the build step.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of message (e.g., INFO, WARNING, ERROR) indicating its severity and purpose.
    /// </summary>
    [JsonPropertyName("messageType")]
    public required MessageType MessageType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
