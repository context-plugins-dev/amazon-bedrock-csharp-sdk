using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CredentialProviderConfiguration
{
    /// <summary>
    /// The type of credential provider. This field specifies which authentication method the gateway uses.
    /// </summary>
    [JsonPropertyName("credentialProviderType")]
    public required CredentialProviderType CredentialProviderType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProvider")]
    public CredentialProviderModel? CredentialProvider { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
