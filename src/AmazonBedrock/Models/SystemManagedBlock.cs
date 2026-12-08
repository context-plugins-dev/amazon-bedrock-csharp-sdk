using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SystemManagedBlock
{
    /// <summary>
    /// The identifier of the system or process that manages this rule.
    /// </summary>
    [JsonPropertyName("managedBy")]
    public required string ManagedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
