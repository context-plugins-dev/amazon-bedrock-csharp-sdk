using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesResetTokenVaultKeyMaterialRequest
{
    /// <summary>
    /// The unique identifier of the token vault to reset. To reset your account's default token vault, specify default.
    /// </summary>
    [JsonPropertyName("tokenVaultId")]
    public required string TokenVaultId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
