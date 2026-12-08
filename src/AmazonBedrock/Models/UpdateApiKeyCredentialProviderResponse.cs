using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdateApiKeyCredentialProviderResponse
{
    [JsonPropertyName("apiKeySecretArn")]
    public required Secret ApiKeySecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON key used to extract the API key value from the Amazon Web Services Secrets Manager secret.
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

    /// <summary>
    /// The name of the API key credential provider.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the API key credential provider.
    /// </summary>
    [JsonPropertyName("credentialProviderArn")]
    public required string CredentialProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the API key credential provider was created.
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required string CreatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the API key credential provider was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedTime")]
    public required string LastUpdatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
