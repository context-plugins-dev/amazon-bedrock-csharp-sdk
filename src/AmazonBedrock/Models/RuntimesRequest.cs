using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RuntimesRequest
{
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
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("agentRuntimeArtifact")]
    public required AgentRuntimeArtifact AgentRuntimeArtifact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The description of the AgentCore Runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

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
    [JsonPropertyName("protocolConfiguration")]
    public ProtocolConfiguration? ProtocolConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleConfiguration")]
    public LifecycleConfiguration? LifecycleConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hooksConfiguration")]
    public RuntimeHooksConfiguration? HooksConfiguration { get; init; }

    /// <summary>
    /// Environment variables to set in the AgentCore Runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The filesystem configurations to mount into the AgentCore Runtime. Use filesystem configurations to provide persistent storage to your AgentCore Runtime sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<FilesystemConfiguration>? FilesystemConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderConfiguration")]
    public CapacityProviderConfiguration? CapacityProviderConfiguration { get; init; }

    /// <summary>
    /// A map of tag keys and values to assign to the agent runtime. Tags enable you to categorize your resources in different ways, for example, by purpose, owner, or environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The version of the runtime platform to use for the AgentCore Runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// The additional ports on the AgentCore Runtime that are reachable through the runtime's session URL. Specify one to five non-overlapping entries, each containing either a single port or an inclusive port range. Ports must be between 8000 and 12000, excluding the reserved port 8443.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedPorts")]
    public IReadOnlyList<AllowedPort>? AllowedPorts { get; init; }

    /// <summary>
    /// The resource configurations for the AgentCore Runtime, such as the minimum amount of memory to allocate to the runtime. You can specify at most one resource configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceConfigurations")]
    public IReadOnlyList<ResourceConfiguration>? ResourceConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuntimesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentRuntimeName.ValueEquals(other.AgentRuntimeName)
            && AgentRuntimeArtifact.ValueEquals(other.AgentRuntimeArtifact)
            && RoleArn.ValueEquals(other.RoleArn)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && AuthorizerConfiguration.ValueEquals(other.AuthorizerConfiguration)
            && RequestHeaderConfiguration.ValueEquals(other.RequestHeaderConfiguration)
            && ProtocolConfiguration.ValueEquals(other.ProtocolConfiguration)
            && LifecycleConfiguration.ValueEquals(other.LifecycleConfiguration)
            && HooksConfiguration.ValueEquals(other.HooksConfiguration)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && CapacityProviderConfiguration.ValueEquals(other.CapacityProviderConfiguration)
            && Tags.ValueEquals(other.Tags)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && AllowedPorts.ValueEquals(other.AllowedPorts)
            && ResourceConfigurations.ValueEquals(other.ResourceConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentRuntimeName);
        hash.AddValue(AgentRuntimeArtifact);
        hash.AddValue(RoleArn);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(AuthorizerConfiguration);
        hash.AddValue(RequestHeaderConfiguration);
        hash.AddValue(ProtocolConfiguration);
        hash.AddValue(LifecycleConfiguration);
        hash.AddValue(HooksConfiguration);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(CapacityProviderConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(PlatformVersion);
        hash.AddValue(AllowedPorts);
        hash.AddValue(ResourceConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
