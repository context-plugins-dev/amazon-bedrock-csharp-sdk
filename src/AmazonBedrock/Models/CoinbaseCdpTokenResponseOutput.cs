using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CoinbaseCdpTokenResponseOutput
{
    /// <summary>
    /// Bearer Token for Authorization header.
    /// </summary>
    [JsonPropertyName("bearerToken")]
    public required string BearerToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Wallet Auth Token for X-Wallet-Auth header.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("walletAuthToken")]
    public string? WalletAuthToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
