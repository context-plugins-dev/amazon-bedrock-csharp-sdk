using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record StripePrivyConfigurationOutput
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

    [JsonPropertyName("appSecretArn")]
    public required Secret AppSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON key used to extract the app secret value from the Amazon Web Services Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appSecretJsonKey")]
    public string? AppSecretJsonKey { get; init; }

    /// <summary>
    /// The source type of the app secret. Either MANAGED if the secret is managed by the service, or EXTERNAL if managed by the user in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appSecretSource")]
    public AppSecretSource? AppSecretSource { get; init; }

    [JsonPropertyName("authorizationPrivateKeyArn")]
    public required Secret AuthorizationPrivateKeyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON key used to extract the authorization private key value from the Amazon Web Services Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationPrivateKeyJsonKey")]
    public string? AuthorizationPrivateKeyJsonKey { get; init; }

    /// <summary>
    /// The source type of the authorization private key. Either MANAGED if the secret is managed by the service, or EXTERNAL if managed by the user in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationPrivateKeySource")]
    public AuthorizationPrivateKeySource? AuthorizationPrivateKeySource { get; init; }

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
