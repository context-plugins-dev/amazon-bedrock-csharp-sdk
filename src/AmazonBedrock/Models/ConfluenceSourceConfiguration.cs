using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ConfluenceSourceConfiguration
{
    /// <summary>
    /// The Confluence host URL or instance URL.
    /// </summary>
    [JsonPropertyName("hostUrl")]
    public required string HostUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The supported host type, whether online/cloud or server/on-premises.
    /// </summary>
    [JsonPropertyName("hostType")]
    public string HostType { get; } = "SAAS";

    /// <summary>
    /// The supported authentication type to authenticate and connect to your Confluence instance.
    /// </summary>
    [JsonPropertyName("authType")]
    public required AuthType AuthType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name of an Secrets Manager secret that stores your authentication credentials for your Confluence instance URL. For more information on the key-value pairs that must be included in your secret, depending on your authentication type, see Confluence connection configuration.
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
