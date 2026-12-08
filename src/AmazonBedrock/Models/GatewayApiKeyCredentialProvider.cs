using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GatewayApiKeyCredentialProvider
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the API key credential provider. This ARN identifies the provider in Amazon Web Services.
    /// </summary>
    [JsonPropertyName("providerArn")]
    public required string ProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the credential parameter for the API key. This parameter name is used when sending the API key to the target endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialParameterName")]
    public string? CredentialParameterName { get; init; }

    /// <summary>
    /// The prefix for the API key credential. This prefix is added to the API key when sending it to the target endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialPrefix")]
    public string? CredentialPrefix { get; init; }

    /// <summary>
    /// The location of the API key credential. This field specifies where in the request the API key should be placed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialLocation")]
    public CredentialLocation? CredentialLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
