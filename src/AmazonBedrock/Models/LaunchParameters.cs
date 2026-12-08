using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record LaunchParameters
{
    /// <summary>
    /// The operating system and CPU architecture for the instances.
    /// </summary>
    [JsonPropertyName("operatingSystem")]
    public required OperatingSystemEnum OperatingSystem
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("instanceRequirements")]
    public required InstanceRequirements InstanceRequirements
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The block device mappings for instance store (ephemeral) volumes. You can specify up to five mappings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeralVolumes")]
    public IReadOnlyList<EphemeralBlockDeviceMapping>? EphemeralVolumes { get; init; }

    /// <summary>
    /// The monitoring level for the instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitoring")]
    public Monitoring? Monitoring { get; init; }

    /// <summary>
    /// The license configurations to associate with the instances. You can specify up to five configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licenseSpecifications")]
    public IReadOnlyList<LicenseSpecification>? LicenseSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityReservationSpecification")]
    public CapacityReservationSpecification? CapacityReservationSpecification { get; init; }

    /// <summary>
    /// The name of the SSH key pair to configure on the instances for SSH connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sshKeyName")]
    public string? SshKeyName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM instance profile to associate with launched instances. If provided, this overrides the default instance profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceProfileArn")]
    public string? InstanceProfileArn { get; init; }

    /// <summary>
    /// The tags to propagate to all Amazon EC2 resources (instances, volumes, and network interfaces) that the capacity provider creates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagatedTags")]
    public IReadOnlyDictionary<string, string>? PropagatedTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LaunchParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OperatingSystem.ValueEquals(other.OperatingSystem)
            && InstanceRequirements.ValueEquals(other.InstanceRequirements)
            && EphemeralVolumes.ValueEquals(other.EphemeralVolumes)
            && Monitoring.ValueEquals(other.Monitoring)
            && LicenseSpecifications.ValueEquals(other.LicenseSpecifications)
            && CapacityReservationSpecification.ValueEquals(other.CapacityReservationSpecification)
            && SshKeyName.ValueEquals(other.SshKeyName)
            && InstanceProfileArn.ValueEquals(other.InstanceProfileArn)
            && PropagatedTags.ValueEquals(other.PropagatedTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OperatingSystem);
        hash.AddValue(InstanceRequirements);
        hash.AddValue(EphemeralVolumes);
        hash.AddValue(Monitoring);
        hash.AddValue(LicenseSpecifications);
        hash.AddValue(CapacityReservationSpecification);
        hash.AddValue(SshKeyName);
        hash.AddValue(InstanceProfileArn);
        hash.AddValue(PropagatedTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
