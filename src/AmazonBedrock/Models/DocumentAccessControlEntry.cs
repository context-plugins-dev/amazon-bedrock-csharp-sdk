using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DocumentAccessControlEntry
{
    /// <summary>
    /// The user identifier.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of principal.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "USER";

    /// <summary>
    /// Whether to allow or deny access.
    /// </summary>
    [JsonPropertyName("access")]
    public required Access Access
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
