using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GatewaysTargetsRequestUpdateGatewayTarget
{
    /// <summary>
    /// The updated name for the gateway target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The updated description for the gateway target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("targetConfiguration")]
    public required TargetConfiguration TargetConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated credential provider configurations for the gateway target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviderConfigurations")]
    public IReadOnlyList<CredentialProviderConfiguration>? CredentialProviderConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataConfiguration")]
    public BedrockAgentcoreControlMetadataConfiguration? MetadataConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateEndpoint")]
    public PrivateEndpoint? PrivateEndpoint { get; init; }

    /// <summary>
    /// The private certificate authority (CA) configurations for the gateway target. Use this to have the gateway trust a private CA when it establishes TLS connections to the target endpoint. Provide each certificate by reference to an Amazon S3 object or an Amazon Web Services Secrets Manager secret. You can specify only one certificate authority configuration in this list. To remove a previously configured certificate authority, omit this field on update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateConfigurations")]
    public IReadOnlyList<CertificateConfiguration>? CertificateConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewaysTargetsRequestUpdateGatewayTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && TargetConfiguration.ValueEquals(other.TargetConfiguration)
            && CredentialProviderConfigurations.ValueEquals(other.CredentialProviderConfigurations)
            && MetadataConfiguration.ValueEquals(other.MetadataConfiguration)
            && PrivateEndpoint.ValueEquals(other.PrivateEndpoint)
            && CertificateConfigurations.ValueEquals(other.CertificateConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(TargetConfiguration);
        hash.AddValue(CredentialProviderConfigurations);
        hash.AddValue(MetadataConfiguration);
        hash.AddValue(PrivateEndpoint);
        hash.AddValue(CertificateConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
