using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdateGatewayTargetResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway.
    /// </summary>
    [JsonPropertyName("gatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the updated gateway target.
    /// </summary>
    [JsonPropertyName("targetId")]
    public required string TargetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the gateway target was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the gateway target was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The current status of the updated gateway target.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdateGatewayTargetResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reasons for the current status of the updated gateway target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReasons")]
    public IReadOnlyList<string>? StatusReasons { get; init; }

    /// <summary>
    /// The updated name of the gateway target.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated description of the gateway target.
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
    [JsonPropertyName("credentialProviderConfigurations")]
    public required IReadOnlyList<CredentialProviderConfiguration> CredentialProviderConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time at which the targets were last synchronized.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSynchronizedAt")]
    public DateTimeOffset? LastSynchronizedAt { get; init; }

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
    /// The managed resources created by the gateway for private endpoint connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateEndpointManagedResources")]
    public IReadOnlyList<ManagedResourceDetails>? PrivateEndpointManagedResources { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationData")]
    public AuthorizationData? AuthorizationData { get; init; }

    /// <summary>
    /// The protocol type of the updated gateway target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolType")]
    public ProtocolTypeUpdateGatewayTargetResponse? ProtocolType { get; init; }

    /// <summary>
    /// The private certificate authority (CA) configurations for the gateway target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateConfigurations")]
    public IReadOnlyList<CertificateConfiguration>? CertificateConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGatewayTargetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GatewayArn.ValueEquals(other.GatewayArn)
            && TargetId.ValueEquals(other.TargetId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Status.ValueEquals(other.Status)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && TargetConfiguration.ValueEquals(other.TargetConfiguration)
            && CredentialProviderConfigurations.ValueEquals(other.CredentialProviderConfigurations)
            && LastSynchronizedAt.ValueEquals(other.LastSynchronizedAt)
            && MetadataConfiguration.ValueEquals(other.MetadataConfiguration)
            && PrivateEndpoint.ValueEquals(other.PrivateEndpoint)
            && PrivateEndpointManagedResources.ValueEquals(other.PrivateEndpointManagedResources)
            && AuthorizationData.ValueEquals(other.AuthorizationData)
            && ProtocolType.ValueEquals(other.ProtocolType)
            && CertificateConfigurations.ValueEquals(other.CertificateConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GatewayArn);
        hash.AddValue(TargetId);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Status);
        hash.AddValue(StatusReasons);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(TargetConfiguration);
        hash.AddValue(CredentialProviderConfigurations);
        hash.AddValue(LastSynchronizedAt);
        hash.AddValue(MetadataConfiguration);
        hash.AddValue(PrivateEndpoint);
        hash.AddValue(PrivateEndpointManagedResources);
        hash.AddValue(AuthorizationData);
        hash.AddValue(ProtocolType);
        hash.AddValue(CertificateConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
