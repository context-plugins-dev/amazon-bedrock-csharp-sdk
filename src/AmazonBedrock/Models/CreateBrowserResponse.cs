using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateBrowserResponse
{
    /// <summary>
    /// The unique identifier of the created browser.
    /// </summary>
    [JsonPropertyName("browserId")]
    public required string BrowserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the created browser.
    /// </summary>
    [JsonPropertyName("browserArn")]
    public required string BrowserArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the browser was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The current status of the browser.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockBrowsersApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
