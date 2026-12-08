using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CoinbaseCdpTokenRequestInput
{
    /// <summary>
    /// The HTTP method for the payment API request.
    /// </summary>
    [JsonPropertyName("requestMethod")]
    public required RequestMethod RequestMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The host for the payment API request. Defaults to "api.cdp.coinbase.com".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestHost")]
    public string? RequestHost { get; init; }

    /// <summary>
    /// The path of the payment API request.
    /// </summary>
    [JsonPropertyName("requestPath")]
    public required string RequestPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Set to true for wallet write operations (requires walletSecret configured).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeWalletAuthToken")]
    public bool? IncludeWalletAuthToken { get; init; }

    /// <summary>
    /// Request body JSON — used to generate wallet auth JWT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestBody")]
    public string? RequestBody { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
