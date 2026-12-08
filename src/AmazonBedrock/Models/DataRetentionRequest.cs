using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataRetentionRequest
{
    /// <summary>
    /// The data retention mode to set for the account.
    /// </summary>
    [JsonPropertyName("mode")]
    public required ModeDataRetentionRequest Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
