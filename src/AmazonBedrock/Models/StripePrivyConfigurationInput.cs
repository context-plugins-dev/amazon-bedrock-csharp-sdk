using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record StripePrivyConfigurationInput
{
    /// <summary>
    /// The app ID provided by Privy.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The app secret provided by Privy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appSecret")]
    public string? AppSecret { get; init; }

    /// <summary>
    /// The source type of the app secret. Use MANAGED if the secret is managed by the service, or EXTERNAL if you manage the secret yourself in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appSecretSource")]
    public AppSecretSourceStripePrivyConfigurationInput? AppSecretSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appSecretConfig")]
    public SecretReference? AppSecretConfig { get; init; }

    /// <summary>
    /// The authorization private key for the Stripe Privy integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationPrivateKey")]
    public string? AuthorizationPrivateKey { get; init; }

    /// <summary>
    /// The source type of the authorization private key. Use MANAGED if the secret is managed by the service, or EXTERNAL if you manage the secret yourself in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationPrivateKeySource")]
    public AuthorizationPrivateKeySourceStripePrivyConfigurationInput? AuthorizationPrivateKeySource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationPrivateKeyConfig")]
    public SecretReference? AuthorizationPrivateKeyConfig { get; init; }

    /// <summary>
    /// The authorization ID for the Stripe Privy integration.
    /// </summary>
    [JsonPropertyName("authorizationId")]
    public required string AuthorizationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
