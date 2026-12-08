using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BrowserProfileSummary
{
    /// <summary>
    /// The unique identifier of the browser profile.
    /// </summary>
    [JsonPropertyName("profileId")]
    public required string ProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the browser profile.
    /// </summary>
    [JsonPropertyName("profileArn")]
    public required string ProfileArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the browser profile.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the browser profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current status of the browser profile. Possible values include READY, SAVING, DELETING, and DELETED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockBrowserProfilesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the browser profile was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the browser profile was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    /// <summary>
    /// The timestamp when browser session data was last saved to this profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSavedAt")]
    public DateTimeOffset? LastSavedAt { get; init; }

    /// <summary>
    /// The identifier of the browser session from which data was last saved to this profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSavedBrowserSessionId")]
    public string? LastSavedBrowserSessionId { get; init; }

    /// <summary>
    /// The identifier of the browser from which data was last saved to this profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSavedBrowserId")]
    public string? LastSavedBrowserId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
