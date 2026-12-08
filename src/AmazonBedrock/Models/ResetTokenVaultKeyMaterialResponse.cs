using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ResetTokenVaultKeyMaterialResponse
{
    /// <summary>
    /// The ID of the token vault.
    /// </summary>
    [JsonPropertyName("tokenVaultId")]
    public required string TokenVaultId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("kmsConfiguration")]
    public required KmsConfiguration KmsConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the token vault was last modified.
    /// </summary>
    [JsonPropertyName("lastModifiedDate")]
    public required string LastModifiedDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
