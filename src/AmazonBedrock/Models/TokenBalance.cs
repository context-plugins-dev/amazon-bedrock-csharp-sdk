using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record TokenBalance
{
    /// <summary>
    /// Raw balance in the smallest denomination (e.g., USDC base units where 1 USDC = 1000000).
    /// </summary>
    [JsonPropertyName("amount")]
    public required string Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of decimal places for the token (e.g., 6 for USDC).
    /// </summary>
    [JsonPropertyName("decimals")]
    public required int Decimals { get; init; }

    /// <summary>
    /// The supported token for this balance.
    /// </summary>
    [JsonPropertyName("token")]
    public string Token { get; } = "USDC";

    /// <summary>
    /// The blockchain network family (ETHEREUM or SOLANA).
    /// </summary>
    [JsonPropertyName("network")]
    public required NetworkTokenBalance Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specific blockchain chain.
    /// </summary>
    [JsonPropertyName("chain")]
    public required Chain Chain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
