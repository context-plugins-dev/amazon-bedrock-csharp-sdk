using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RegistryRecordCredentialProviderConfiguration
{
    /// <summary>
    /// The type of credential provider. OAUTH - OAuth-based authentication. IAM - Amazon Web Services IAM-based authentication using SigV4 signing.
    /// </summary>
    [JsonPropertyName("credentialProviderType")]
    public required CredentialProviderTypeAmazonBedrockRecordsApi CredentialProviderType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("credentialProvider")]
    public required RegistryRecordCredentialProviderUnion CredentialProvider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
