using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessAgentCoreRuntimeEnvironment
{
    /// <summary>
    /// The ARN of the underlying AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeArn")]
    public required string AgentRuntimeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the underlying AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeName")]
    public required string AgentRuntimeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the underlying AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("agentRuntimeId")]
    public required string AgentRuntimeId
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

    [JsonPropertyName("networkConfiguration")]
    public required NetworkConfiguration NetworkConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The filesystem configurations for the runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<FilesystemConfiguration>? FilesystemConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessAgentCoreRuntimeEnvironment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentRuntimeArn.ValueEquals(other.AgentRuntimeArn)
            && AgentRuntimeName.ValueEquals(other.AgentRuntimeName)
            && AgentRuntimeId.ValueEquals(other.AgentRuntimeId)
            && LifecycleConfiguration.ValueEquals(other.LifecycleConfiguration)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentRuntimeArn);
        hash.AddValue(AgentRuntimeName);
        hash.AddValue(AgentRuntimeId);
        hash.AddValue(LifecycleConfiguration);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
