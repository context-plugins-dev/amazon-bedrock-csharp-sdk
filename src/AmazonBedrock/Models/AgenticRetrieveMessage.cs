using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgenticRetrieveMessage
{
    [JsonPropertyName("content")]
    public required AgenticRetrieveMessageContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The role of the message sender (e.g., user or assistant).
    /// </summary>
    [JsonPropertyName("role")]
    public required RoleAmazonBedrockOperationsApi Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
