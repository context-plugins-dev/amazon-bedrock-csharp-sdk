using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetAgentRuntimeResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeArn")]
    public required string AgentRuntimeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeName")]
    public required string AgentRuntimeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeId")]
    public required string AgentRuntimeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeVersion")]
    public required string AgentRuntimeVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the AgentCore Runtime was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the AgentCore Runtime was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    /// <summary>
    /// The IAM role ARN that provides permissions for the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The current status of the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantRybwgc Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("lifecycleConfiguration")]
    public required LifecycleConfiguration LifecycleConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hooksConfiguration")]
    public RuntimeHooksConfiguration? HooksConfiguration { get; init; }

    /// <summary>
    /// The reason for failure if the AgentCore Runtime is in a failed state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The description of the AgentCore Runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadIdentityDetails")]
    public WorkloadIdentityDetails? WorkloadIdentityDetails { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentRuntimeArtifact")]
    public AgentRuntimeArtifact? AgentRuntimeArtifact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolConfiguration")]
    public ProtocolConfiguration? ProtocolConfiguration { get; init; }

    /// <summary>
    /// Environment variables set in the AgentCore Runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfiguration")]
    public AuthorizerConfiguration? AuthorizerConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestHeaderConfiguration")]
    public RequestHeaderConfiguration? RequestHeaderConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataConfiguration")]
    public RuntimeMetadataConfiguration? MetadataConfiguration { get; init; }

    /// <summary>
    /// The filesystem configurations mounted into the AgentCore Runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<FilesystemConfiguration>? FilesystemConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderConfiguration")]
    public CapacityProviderConfiguration? CapacityProviderConfiguration { get; init; }

    /// <summary>
    /// The version of the runtime platform used by the AgentCore Runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// The additional ports on the AgentCore Runtime that are reachable through the runtime's session URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedPorts")]
    public IReadOnlyList<AllowedPort>? AllowedPorts { get; init; }

    /// <summary>
    /// The resource configurations for the AgentCore Runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceConfigurations")]
    public IReadOnlyList<ResourceConfiguration>? ResourceConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAgentRuntimeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentRuntimeArn.ValueEquals(other.AgentRuntimeArn)
            && AgentRuntimeName.ValueEquals(other.AgentRuntimeName)
            && AgentRuntimeId.ValueEquals(other.AgentRuntimeId)
            && AgentRuntimeVersion.ValueEquals(other.AgentRuntimeVersion)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && RoleArn.ValueEquals(other.RoleArn)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && Status.ValueEquals(other.Status)
            && LifecycleConfiguration.ValueEquals(other.LifecycleConfiguration)
            && HooksConfiguration.ValueEquals(other.HooksConfiguration)
            && FailureReason.ValueEquals(other.FailureReason)
            && Description.ValueEquals(other.Description)
            && WorkloadIdentityDetails.ValueEquals(other.WorkloadIdentityDetails)
            && AgentRuntimeArtifact.ValueEquals(other.AgentRuntimeArtifact)
            && ProtocolConfiguration.ValueEquals(other.ProtocolConfiguration)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && AuthorizerConfiguration.ValueEquals(other.AuthorizerConfiguration)
            && RequestHeaderConfiguration.ValueEquals(other.RequestHeaderConfiguration)
            && MetadataConfiguration.ValueEquals(other.MetadataConfiguration)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && CapacityProviderConfiguration.ValueEquals(other.CapacityProviderConfiguration)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && AllowedPorts.ValueEquals(other.AllowedPorts)
            && ResourceConfigurations.ValueEquals(other.ResourceConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentRuntimeArn);
        hash.AddValue(AgentRuntimeName);
        hash.AddValue(AgentRuntimeId);
        hash.AddValue(AgentRuntimeVersion);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(RoleArn);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(Status);
        hash.AddValue(LifecycleConfiguration);
        hash.AddValue(HooksConfiguration);
        hash.AddValue(FailureReason);
        hash.AddValue(Description);
        hash.AddValue(WorkloadIdentityDetails);
        hash.AddValue(AgentRuntimeArtifact);
        hash.AddValue(ProtocolConfiguration);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(AuthorizerConfiguration);
        hash.AddValue(RequestHeaderConfiguration);
        hash.AddValue(MetadataConfiguration);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(CapacityProviderConfiguration);
        hash.AddValue(PlatformVersion);
        hash.AddValue(AllowedPorts);
        hash.AddValue(ResourceConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
