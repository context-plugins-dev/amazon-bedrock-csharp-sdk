using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BrowserProfilesSaveRequest
{
    /// <summary>
    /// The unique identifier of the browser associated with the session from which to save the profile.
    /// </summary>
    [JsonPropertyName("browserIdentifier")]
    public required string BrowserIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the browser session from which to save the profile. The session must be active when saving the profile.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock AgentCore ignores the request, but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
