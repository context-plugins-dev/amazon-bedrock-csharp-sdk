using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessAgentCoreRuntimeEnvironmentRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleConfiguration")]
    public LifecycleConfiguration? LifecycleConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The filesystem configurations for the runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<FilesystemConfiguration>? FilesystemConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessAgentCoreRuntimeEnvironmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LifecycleConfiguration.ValueEquals(other.LifecycleConfiguration)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LifecycleConfiguration);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
