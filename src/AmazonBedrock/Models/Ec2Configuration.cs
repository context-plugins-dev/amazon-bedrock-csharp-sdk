using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Ec2Configuration
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("launchTemplateSource")]
    public required LaunchTemplateSource LaunchTemplateSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("vpcConfiguration")]
    public required BedrockAgentcoreControlVpcConfiguration VpcConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The named persistent Amazon EBS volumes for the capacity provider. A capacity provider can define up to five volumes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumes")]
    public IReadOnlyList<VolumeConfiguration>? Volumes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleConfiguration")]
    public InstanceLifecycleConfiguration? LifecycleConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootVolume")]
    public RootVolumeConfiguration? RootVolume { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2Configuration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LaunchTemplateSource.ValueEquals(other.LaunchTemplateSource)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && Volumes.ValueEquals(other.Volumes)
            && LifecycleConfiguration.ValueEquals(other.LifecycleConfiguration)
            && RootVolume.ValueEquals(other.RootVolume)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LaunchTemplateSource);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(Volumes);
        hash.AddValue(LifecycleConfiguration);
        hash.AddValue(RootVolume);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
