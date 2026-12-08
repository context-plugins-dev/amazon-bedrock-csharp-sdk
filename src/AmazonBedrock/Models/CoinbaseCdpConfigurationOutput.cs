using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CoinbaseCdpConfigurationOutput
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

    [JsonPropertyName("apiKeySecretArn")]
    public required Secret ApiKeySecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON key used to extract the API key secret value from the Amazon Web Services Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKeySecretJsonKey")]
    public string? ApiKeySecretJsonKey { get; init; }

    /// <summary>
    /// The source type of the API key secret. Either MANAGED if the secret is managed by the service, or EXTERNAL if managed by the user in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKeySecretSource")]
    public ApiKeySecretSourceVariantTbooux? ApiKeySecretSource { get; init; }

    [JsonPropertyName("walletSecretArn")]
    public required Secret WalletSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON key used to extract the wallet secret value from the Amazon Web Services Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("walletSecretJsonKey")]
    public string? WalletSecretJsonKey { get; init; }

    /// <summary>
    /// The source type of the wallet secret. Either MANAGED if the secret is managed by the service, or EXTERNAL if managed by the user in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("walletSecretSource")]
    public WalletSecretSourceCoinbaseCdpConfigurationOutput? WalletSecretSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
