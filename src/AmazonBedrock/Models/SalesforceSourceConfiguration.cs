using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SalesforceSourceConfiguration
{
    /// <summary>
    /// The Salesforce host URL or instance URL.
    /// </summary>
    [JsonPropertyName("hostUrl")]
    public required string HostUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The supported authentication type to authenticate and connect to your Salesforce instance.
    /// </summary>
    [JsonPropertyName("authType")]
    public string AuthType { get; } = "OAUTH2_CLIENT_CREDENTIALS";

    /// <summary>
    /// The Amazon Resource Name of an Secrets Manager secret that stores your authentication credentials for your Salesforce instance URL. For more information on the key-value pairs that must be included in your secret, depending on your authentication type, see Salesforce connection configuration.
    /// </summary>
    [JsonPropertyName("credentialsSecretArn")]
    public required string CredentialsSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
