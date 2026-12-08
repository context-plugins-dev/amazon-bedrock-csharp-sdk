using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesSetTokenVaultCmkRequest
{
    /// <summary>
    /// The unique identifier of the token vault to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenVaultId")]
    public string? TokenVaultId { get; init; }

    [JsonPropertyName("kmsConfiguration")]
    public required KmsConfiguration KmsConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
