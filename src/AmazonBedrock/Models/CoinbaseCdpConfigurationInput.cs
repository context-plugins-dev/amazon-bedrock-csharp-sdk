using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CoinbaseCdpConfigurationInput
{
    /// <summary>
    /// The API key identifier provided by Coinbase Developer Platform.
    /// </summary>
    [JsonPropertyName("apiKeyId")]
    public required string ApiKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The API key secret provided by Coinbase Developer Platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKeySecret")]
    public string? ApiKeySecret { get; init; }

    /// <summary>
    /// The source type of the API key secret for the Coinbase Developer Platform. Use MANAGED if the secret is managed by the service, or EXTERNAL if you manage the secret yourself in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKeySecretSource")]
    public ApiKeySecretSource? ApiKeySecretSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKeySecretConfig")]
    public SecretReference? ApiKeySecretConfig { get; init; }

    /// <summary>
    /// The wallet secret provided by Coinbase Developer Platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("walletSecret")]
    public string? WalletSecret { get; init; }

    /// <summary>
    /// The source type of the wallet secret for the Coinbase Developer Platform. Use MANAGED if the secret is managed by the service, or EXTERNAL if you manage the secret yourself in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("walletSecretSource")]
    public WalletSecretSource? WalletSecretSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("walletSecretConfig")]
    public SecretReference? WalletSecretConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
